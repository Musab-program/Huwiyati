namespace Huwiyati.Application.Authentication.Commands;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Domain.Constants;
using Huwiyati.Domain.Enums;
using Huwiyati.Domain.Entities.Authentication;
using Huwiyati.Domain.Events.Authentication;

/// <summary>
/// Handles user login, multi-role authorization checks, device trust verification, OTP generation for new devices, and JWT token issuance.
/// </summary>
public class LoginHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IEmailService _emailService;
    private readonly IDomainEventHandler<NewDeviceLoginAttemptEvent> _newDeviceLoginAttemptEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="LoginHandler"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    /// <param name="identityService">The identity management service.</param>
    /// <param name="tokenService">The token generation service.</param>
    /// <param name="emailService">The email dispatching service.</param>
    /// <param name="newDeviceLoginAttemptEventHandler">The domain event handler for untrusted device login attempts.</param>
    public LoginHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        ITokenService tokenService,
        IEmailService emailService,
        IDomainEventHandler<NewDeviceLoginAttemptEvent> newDeviceLoginAttemptEventHandler)
    {
        _context = context;
        _identityService = identityService;
        _tokenService = tokenService;
        _emailService = emailService;
        _newDeviceLoginAttemptEventHandler = newDeviceLoginAttemptEventHandler;
    }

    /// <summary>
    /// Authenticates user credentials, validates role permissions, evaluates device trust, and issues authentication tokens.
    /// </summary>
    /// <param name="command">The login command containing credentials, role, and device data.</param>
    /// <param name="cancellation">Cancellation token.</param>
    /// <returns>An API response with the login outcome, tokens, or device verification requirements.</returns>
    public async Task<ApiResponse<LoginResultDto>> LoginHandlerAsync(
        LoginCommand command,
        CancellationToken cancellation = default)
    {
        // 1. Check if the user exists and validate credentials
        var userLoginInfo = await _identityService.CheckUserExistAsync(command.NationalNumber, command.Password, cancellation);

        if (userLoginInfo == null || !userLoginInfo.Succeeded)
        {
            return ApiResponse<LoginResultDto>.Failure(
                "Invalid National Number or Password.",
                statusCode: 401);
        }

        // 1.1 Block login for citizens registered as deceased in Civil Registry
        var person = await _context.Persons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == userLoginInfo.PersonId, cancellation);

        if (person?.PersonStatus == PersonStatus.Deceased)
        {
            return ApiResponse<LoginResultDto>.Failure(
                "Access Denied: This citizen is registered as deceased in the Civil Registry.",
                statusCode: 403);
        }

        // 2. Check if Account is Suspended
        if (userLoginInfo.AccountStatus == AccountStatus.Suspended.ToString())
        {
            return ApiResponse<LoginResultDto>.Failure(
                "Your account has been suspended by administration. Please visit a service center to reactivate your account.",
                statusCode: 403);
        }

        // 3. Check if Account is Deactivated
        if (userLoginInfo.AccountStatus == AccountStatus.Deactivated.ToString())
        {
            return ApiResponse<LoginResultDto>.Failure(
                "Your account is currently deactivated. Please request a reactivation code via /api/v1/account/request-otp.",
                statusCode: 403);
        }

        // 4. Validate that the user actually possesses the requested role in Identity (case-insensitive check)
        var matchedRole = userLoginInfo.Roles
            .FirstOrDefault(r => string.Equals(r, command.RequestedRole, StringComparison.OrdinalIgnoreCase));

        if (matchedRole == null)
        {
            return ApiResponse<LoginResultDto>.Failure(
                $"Access Denied: You do not possess the '{command.RequestedRole}' role.",
                statusCode: 403);
        }

        Guid? validatedOrganizationId = null;
        Guid? validatedBranchId = null;

        // 5. Role & Organization Context Validation for Employee and Admin
        if (string.Equals(matchedRole, AppRoles.Employee, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(matchedRole, AppRoles.Admin, StringComparison.OrdinalIgnoreCase))
        {
            var employeeRecord = await _context.Employees
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userLoginInfo.UserId && e.IsActive, cancellation);

            if (employeeRecord == null)
            {
                return ApiResponse<LoginResultDto>.Failure(
                    "Access Denied: You are not assigned as an active staff member.",
                    statusCode: 403);
            }

            var branch = await _context.OrganizationBranches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == employeeRecord.BranchId && b.IsActive, cancellation);

            if (branch == null)
            {
                return ApiResponse<LoginResultDto>.Failure(
                    "Access Denied: Your assigned branch is inactive or does not exist.",
                    statusCode: 403);
            }

            // If an organization portal context was specified, ensure the employee belongs to this organization
            if (command.OrganizationId.HasValue && command.OrganizationId.Value != Guid.Empty)
            {
                if (branch.OrganizationId != command.OrganizationId.Value)
                {
                    return ApiResponse<LoginResultDto>.Failure(
                        "Access Denied: Your staff account is not affiliated with the selected organization.",
                        statusCode: 403);
                }
            }

            validatedBranchId = branch.Id;
            validatedOrganizationId = branch.OrganizationId;
        }

        // 6. Resolve Citizen Full Name from previously loaded Civil Registry record
        var fullName = person != null
            ? $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim()
            : command.NationalNumber;

        // 7. Device Check (Mandatory)
        var device = await _context.UserDevices
            .FirstOrDefaultAsync(d => d.UserId == userLoginInfo.UserId && d.DeviceIdentifier == command.DeviceIdentifier, cancellation);

        var activeRoles = new List<string> { matchedRole };

        // Case A: Device exists and is trusted -> Direct Login
        if (device != null && device.IsTrusted)
        {
            device.LastLogin = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellation);

            var tokenModel = _tokenService.GenerateToken(
                userLoginInfo.UserId,
                command.NationalNumber,
                fullName,
                userLoginInfo.AccountStatus,
                activeRoles,
                validatedOrganizationId,
                validatedBranchId);

            var refreshTokenEntity = new RefreshToken
            {
                UserId = userLoginInfo.UserId,
                Token = tokenModel.RefreshToken,
                JwtId = Guid.NewGuid().ToString(),
                ExpiryDate = tokenModel.RefreshTokenExpiration,
                IsUsed = false,
                IsRevoked = false
            };
            await _context.RefreshTokens.AddAsync(refreshTokenEntity, cancellation);
            await _context.SaveChangesAsync(cancellation);

            return ApiResponse<LoginResultDto>.Success(
                new LoginResultDto
                {
                    UserId = userLoginInfo.UserId,
                    AccessToken = tokenModel.Token,
                    Expiration = tokenModel.Expiration,
                    RefreshToken = tokenModel.RefreshToken,
                    RefreshTokenExpiration = tokenModel.RefreshTokenExpiration,
                    NationalNumber = command.NationalNumber,
                    FullName = fullName,
                    Email = userLoginInfo.Email,
                    AccountStatus = userLoginInfo.AccountStatus,
                    RequiresDeviceVerification = false
                },
                message: "Login successful.");
        }

        // Case B: Untrusted or New Device -> Register device & generate OTP code
        if (device == null)
        {
            device = new UserDevice
            {
                UserId = userLoginInfo.UserId,
                DeviceIdentifier = command.DeviceIdentifier,
                DeviceName = string.IsNullOrWhiteSpace(command.DeviceName) ? "Unknown Device" : command.DeviceName,
                OperatingSystem = string.IsNullOrWhiteSpace(command.OperatingSystem) ? "Unknown OS" : command.OperatingSystem,
                IsTrusted = false,
                CreatedAt = DateTime.UtcNow
            };
            await _context.UserDevices.AddAsync(device, cancellation);
        }

        var otpCode = new Random().Next(100000, 999999).ToString();
        var verificationCode = new VerificationCode
        {
            UserId = userLoginInfo.UserId,
            Code = otpCode,
            ExpirationTime = DateTime.UtcNow.AddMinutes(5),
            IsUsed = false,
            CreatedAt = DateTime.UtcNow
        };

        await _context.VerificationCodes.AddAsync(verificationCode, cancellation);
        await _context.SaveChangesAsync(cancellation);

        // Trigger NewDeviceLoginAttemptEvent
        var newDeviceLoginAttemptEvent = new NewDeviceLoginAttemptEvent(userLoginInfo.UserId, device.DeviceName);
        await _newDeviceLoginAttemptEventHandler.HandleAsync(newDeviceLoginAttemptEvent, cancellation);

        // Send OTP via Email Service securely
        var targetEmail = userLoginInfo.Email;
        if (string.IsNullOrWhiteSpace(targetEmail))
        {
            var contactInfo = await _identityService.GetUserContactAndPersonIdAsync(userLoginInfo.UserId, cancellation);
            targetEmail = contactInfo?.Email ?? string.Empty;
        }

        if (!string.IsNullOrWhiteSpace(targetEmail))
        {
            var emailSent = await _emailService.SendOtpEmailAsync(
                targetEmail,
                "رمز التحقق - تسجيل الدخول من جهاز جديد",
                otpCode,
                "التحقق من تسجيل الدخول من جهاز جديد",
                cancellation);

            if (!emailSent)
            {
                return ApiResponse<LoginResultDto>.Failure(
                    "Failed to send device verification OTP email. Please try again later.",
                    statusCode: 500);
            }
        }

        return ApiResponse<LoginResultDto>.Success(
            new LoginResultDto
            {
                UserId = userLoginInfo.UserId,
                AccessToken = string.Empty,
                NationalNumber = command.NationalNumber,
                FullName = fullName,
                Email = targetEmail,
                AccountStatus = userLoginInfo.AccountStatus,
                RequiresDeviceVerification = true
            },
            message: "New device detected. A verification OTP code has been sent to your registered email.");
    }
}
