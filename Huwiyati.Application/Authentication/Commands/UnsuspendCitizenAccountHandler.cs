namespace Huwiyati.Application.Authentication.Commands;

using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Enums;
using Huwiyati.Domain.Events.Authentication;

/// <summary>
/// Command handler for lifting an administrative suspension from a citizen account by SuperAdmin or Civil Registry Admin.
/// </summary>
public class UnsuspendCitizenAccountHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IDomainEventHandler<AccountUnsuspendedEvent> _accountUnsuspendedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="UnsuspendCitizenAccountHandler"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    /// <param name="identityService">The identity management service.</param>
    /// <param name="accountUnsuspendedEventHandler">The domain event handler for unsuspension email and notification alerts.</param>
    public UnsuspendCitizenAccountHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IDomainEventHandler<AccountUnsuspendedEvent> accountUnsuspendedEventHandler)
    {
        _context = context;
        _identityService = identityService;
        _accountUnsuspendedEventHandler = accountUnsuspendedEventHandler;
    }

    /// <summary>
    /// Lifts the administrative suspension on the target citizen account and restores active access.
    /// </summary>
    /// <param name="currentUserId">The authenticated administrator user identifier.</param>
    /// <param name="command">The unsuspension command payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response with the updated citizen account status DTO.</returns>
    public async Task<ApiResponse<CitizenAccountStatusDto>> UnsuspendAsync(
        Guid currentUserId,
        UnsuspendCitizenAccountCommand command,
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
            "Cannot unsuspend an account for a citizen registered as deceased in Civil Registry.",
            cancellationToken);

        if (resolveError != null)
        {
            return resolveError;
        }

        if (userDetails!.UserId == currentUserId)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("You cannot unsuspend your own account.", statusCode: 400);
        }

        if (userDetails.Status != AccountStatus.Suspended)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure(
                $"Account is not suspended. Current status is '{userDetails.Status}'.",
                statusCode: 400);
        }

        // 3. Restore account status to Active
        var isUpdated = await _identityService.ChangeAccountStatusAsync(userDetails.UserId, AccountStatus.Active, cancellationToken);
        if (!isUpdated)
        {
            return ApiResponse<CitizenAccountStatusDto>.Failure("Failed to update citizen account status.", statusCode: 500);
        }

        // 4. Send email & record in-app notification
        await _accountUnsuspendedEventHandler.HandleAsync(
            new AccountUnsuspendedEvent(userDetails.UserId, userDetails.Email),
            cancellationToken);

        return ApiResponse<CitizenAccountStatusDto>.Success(
            CitizenAccountManagementHelper.BuildStatusDto(person!, userDetails, AccountStatus.Active, userDetails.ActivatedAt ?? DateTime.UtcNow),
            message: "Citizen account suspension has been lifted successfully.");
    }
}
