namespace Huwiyati.Application.Authentication.Commands;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Constants;
using Huwiyati.Domain.Enums;
using Huwiyati.Domain.Events.Authentication;

/// <summary>
/// Command handler for administratively suspending a citizen account by SuperAdmin or Civil Registry Admin.
/// </summary>
public class SuspendCitizenAccountHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IDomainEventHandler<AccountSuspendedEvent> _accountSuspendedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="SuspendCitizenAccountHandler"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    /// <param name="identityService">The identity management service.</param>
    /// <param name="accountSuspendedEventHandler">The domain event handler for suspension email and notification alerts.</param>
    public SuspendCitizenAccountHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IDomainEventHandler<AccountSuspendedEvent> accountSuspendedEventHandler)
    {
        _context = context;
        _identityService = identityService;
        _accountSuspendedEventHandler = accountSuspendedEventHandler;
    }

    /// <summary>
    /// Suspends the target citizen account, revokes active refresh tokens, untrusts devices, and dispatches alerts.
    /// </summary>
    /// <param name="currentUserId">The authenticated administrator user identifier.</param>
    /// <param name="command">The suspension command payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response with the updated citizen account status DTO.</returns>
    public async Task<ApiResponse<CitizenAccountStatusDto>> SuspendAsync(
        Guid currentUserId,
        SuspendCitizenAccountCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify caller is SuperAdmin or active Civil Registry Admin
        var access = await _context.ValidateCivilRegistryStaffAccessAsync(
            _identityService, currentUserId, allowSuperAdmin: true, allowEmployee: false, cancellationToken);

        if (!access.IsAuthorized)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(access.ErrorMessage, statusCode: access.StatusCode);
        }

        // 2. Resolve target Person and User account
        var (person, userDetails, resolveError) = await CitizenAccountManagementHelper.ResolveRegisteredCitizenAccountAsync(
            _context,
            _identityService,
            command.NationalNumber,
            "Cannot suspend an account for a citizen registered as deceased in Civil Registry.",
            cancellationToken);

        if (resolveError != null)
        {
            return resolveError;
        }

        if (userDetails!.UserId == currentUserId)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("You cannot suspend your own account.", statusCode: 400);
        }

        // 3. Protect SuperAdmin and restrict suspending another Admin to SuperAdmin only
        var callerRoles = await _identityService.GetUserRolesAsync(currentUserId, cancellationToken);
        var targetRoles = await _identityService.GetUserRolesAsync(userDetails.UserId, cancellationToken);

        if (targetRoles.Contains(AppRoles.SuperAdmin))
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("SuperAdmin accounts cannot be suspended.", statusCode: 403);
        }

        if (targetRoles.Contains(AppRoles.Admin) && !callerRoles.Contains(AppRoles.SuperAdmin))
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(
                "Only SuperAdmin can suspend a branch administrator's account.",
                statusCode: 403);
        }

        if (userDetails.Status == AccountStatus.Suspended)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("Citizen account is already suspended.", statusCode: 400);
        }

        // 4. Update account status to Suspended
        var isUpdated = await _identityService.ChangeAccountStatusAsync(userDetails.UserId, AccountStatus.Suspended, cancellationToken);
        if (!isUpdated)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("Failed to update citizen account status.", statusCode: 500);
        }

        // 5. Revoke all active refresh tokens and untrust registered devices
        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userDetails.UserId && !rt.IsRevoked && !rt.IsUsed)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
        }

        var trustedDevices = await _context.UserDevices
            .Where(d => d.UserId == userDetails.UserId && d.IsTrusted)
            .ToListAsync(cancellationToken);

        foreach (var device in trustedDevices)
        {
            device.IsTrusted = false;
        }

        await _context.SaveChangesAsync(cancellationToken);

        // 6. Send email & record in-app notification
        await _accountSuspendedEventHandler.HandleAsync(
            new AccountSuspendedEvent(userDetails.UserId, userDetails.Email, command.Reason.Trim()),
            cancellationToken);

        return ApiResponse<CitizenAccountStatusDto>.Success(
            CitizenAccountManagementHelper.BuildStatusDto(person!, userDetails, AccountStatus.Suspended, userDetails.ActivatedAt),
            message: "Citizen account has been suspended successfully.");
    }
}
