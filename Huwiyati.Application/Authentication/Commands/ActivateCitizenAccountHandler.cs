namespace Huwiyati.Application.Authentication.Commands;

using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Domain.Enums;

/// <summary>
/// Command handler for staff-initiated manual activation of citizen accounts upon branch verification.
/// </summary>
public class ActivateCitizenAccountHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;

    /// <summary>
    /// Initializes a new instance of the <see cref="ActivateCitizenAccountHandler"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    /// <param name="identityService">The identity management service.</param>
    public ActivateCitizenAccountHandler(
        IApplicationDbContext context,
        IIdentityService identityService)
    {
        _context = context;
        _identityService = identityService;
    }

    /// <summary>
    /// Activates the citizen account matching the specified national number for Civil Registry staff.
    /// </summary>
    /// <param name="currentUserId">The authenticated Civil Registry staff user identifier.</param>
    /// <param name="nationalNumber">The citizen's national identification number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response with the updated account status DTO.</returns>
    public async Task<ApiResponse<CitizenAccountStatusDto>> ActivateAccountAsync(
        Guid currentUserId,
        string nationalNumber,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify caller belongs to an active Civil Registry branch
        var access = await _context.ValidateCivilRegistryStaffAccessAsync(
            _identityService, currentUserId, allowSuperAdmin: false, allowEmployee: true, cancellationToken);

        if (!access.IsAuthorized)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(access.ErrorMessage, statusCode: access.StatusCode);
        }

        // 2. Resolve Person and registered User Account
        var (person, userDetails, resolveError) = await CitizenAccountManagementHelper.ResolveRegisteredCitizenAccountAsync(
            _context,
            _identityService,
            nationalNumber,
            "Cannot activate an account for a citizen registered as deceased in Civil Registry.",
            cancellationToken);

        if (resolveError != null)
        {
            return resolveError;
        }

        // 3. Verify current account status
        if (userDetails!.Status == AccountStatus.Active)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(
                "Citizen account is already active.",
                statusCode: 400);
        }

        if (userDetails.Status == AccountStatus.Suspended || userDetails.Status == AccountStatus.Deactivated)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(
                $"Cannot activate account because its status is '{userDetails.Status}'.",
                statusCode: 400);
        }

        // 4. Update status to Active via Identity Service
        var isUpdated = await _identityService.ChangeAccountStatusAsync(userDetails.UserId, AccountStatus.Active, cancellationToken);

        if (!isUpdated)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(
                "Failed to update citizen account status.",
                statusCode: 500);
        }

        return ApiResponse<CitizenAccountStatusDto>.Success(
            CitizenAccountManagementHelper.BuildStatusDto(person!, userDetails, AccountStatus.Active, DateTime.UtcNow),
            message: "Citizen account has been successfully activated.");
    }
}
