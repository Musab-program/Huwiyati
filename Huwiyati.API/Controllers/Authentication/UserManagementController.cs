namespace Huwiyati.API.Controllers.Authentication;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Huwiyati.Domain.Constants;
using Huwiyati.Application.Authentication.Commands;
using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Application.Authentication.Queries;
using Huwiyati.Application.Common.Interfaces;

/// <summary>
/// Handles administrative citizen account queries and management for authorized staff and SuperAdmin.
/// Previously part of AccountController.
/// </summary>
[ApiController]
[Route("api/v1/users-management")]
public class UserManagementController : ControllerBase
{
    private readonly GetCitizenAccountStatusHandler _getCitizenAccountStatusHandler;
    private readonly ActivateCitizenAccountHandler _activateCitizenAccountHandler;
    private readonly SuspendCitizenAccountHandler _suspendCitizenAccountHandler;
    private readonly UnsuspendCitizenAccountHandler _unsuspendCitizenAccountHandler;
    private readonly GetAllUserAccountsHandler _getAllUserAccountsHandler;
    private readonly IIdentityService _identityService;

    /// <summary>
    /// Initializes a new instance of the <see cref="UserManagementController"/> class.
    /// </summary>
    public UserManagementController(
        GetCitizenAccountStatusHandler getCitizenAccountStatusHandler,
        ActivateCitizenAccountHandler activateCitizenAccountHandler,
        SuspendCitizenAccountHandler suspendCitizenAccountHandler,
        UnsuspendCitizenAccountHandler unsuspendCitizenAccountHandler,
        GetAllUserAccountsHandler getAllUserAccountsHandler,
        IIdentityService identityService)
    {
        _getCitizenAccountStatusHandler = getCitizenAccountStatusHandler;
        _activateCitizenAccountHandler = activateCitizenAccountHandler;
        _suspendCitizenAccountHandler = suspendCitizenAccountHandler;
        _unsuspendCitizenAccountHandler = unsuspendCitizenAccountHandler;
        _getAllUserAccountsHandler = getAllUserAccountsHandler;
        _identityService = identityService;
    }

    /// <summary>
    /// Retrieves the registration and account activation status of a citizen by national number.
    /// Route: GET api/v1/users-management/citizen-status/{nationalNumber}
    /// </summary>
    /// <param name="nationalNumber">The citizen national number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response with citizen account status details.</returns>
    [HttpGet("citizen-status/{nationalNumber}")]
    [Authorize(Roles = $"{AppRoles.Employee},{AppRoles.Admin}")]
    public async Task<IActionResult> GetCitizenAccountStatus(string nationalNumber, CancellationToken cancellationToken)
    {
        var currentUserId = _identityService.GetUserIdFromClaims(User);
        var result = await _getCitizenAccountStatusHandler.GetCitizenAccountStatusAsync(currentUserId, nationalNumber, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Activates a citizen account manually by an authorized civil registry employee or administrator.
    /// Route: POST api/v1/users-management/activate-citizen
    /// </summary>
    /// <param name="request">Request containing citizen national number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response confirming account activation.</returns>
    [HttpPost("activate-citizen")]
    [Authorize(Roles = $"{AppRoles.Employee},{AppRoles.Admin}")]
    public async Task<IActionResult> ActivateCitizenAccount([FromBody] ActivateCitizenAccountRequestDto request, CancellationToken cancellationToken)
    {
        var currentUserId = _identityService.GetUserIdFromClaims(User);
        var result = await _activateCitizenAccountHandler.ActivateAccountAsync(currentUserId, request.NationalNumber, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Administratively suspends a citizen account by SuperAdmin or an authorized Civil Registry branch administrator.
    /// Route: POST api/v1/users-management/suspend-citizen
    /// </summary>
    /// <param name="command">Request containing citizen national number and documented reason.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response confirming account suspension.</returns>
    [HttpPost("suspend-citizen")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.SuperAdmin}")]
    public async Task<IActionResult> SuspendCitizenAccount([FromBody] SuspendCitizenAccountCommand command, CancellationToken cancellationToken)
    {
        var currentUserId = _identityService.GetUserIdFromClaims(User);
        var result = await _suspendCitizenAccountHandler.SuspendAsync(currentUserId, command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Lifts an administrative suspension from a citizen account by SuperAdmin or an authorized Civil Registry branch administrator.
    /// Route: POST api/v1/users-management/unsuspend-citizen
    /// </summary>
    /// <param name="command">Request containing citizen national number.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response confirming account unsuspension.</returns>
    [HttpPost("unsuspend-citizen")]
    [Authorize(Roles = $"{AppRoles.Admin},{AppRoles.SuperAdmin}")]
    public async Task<IActionResult> UnsuspendCitizenAccount([FromBody] UnsuspendCitizenAccountCommand command, CancellationToken cancellationToken)
    {
        var currentUserId = _identityService.GetUserIdFromClaims(User);
        var result = await _unsuspendCitizenAccountHandler.UnsuspendAsync(currentUserId, command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    /// <summary>
    /// Retrieves all registered user accounts across the platform. Accessible only by SuperAdmin.
    /// Route: GET api/v1/users-management/all-users
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response containing list of all registered user accounts.</returns>
    [HttpGet("all-users")]
    [Authorize(Roles = AppRoles.SuperAdmin)]
    public async Task<IActionResult> GetAllUserAccounts(CancellationToken cancellationToken)
    {
        var result = await _getAllUserAccountsHandler.GetAllUserAccountsAsync(cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
