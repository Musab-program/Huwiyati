using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Enums;
using System.Security.Claims;

namespace Huwiyati.Application.Common.Interfaces;

/// <summary>
/// Provides identity management services including user creation, authentication, role assignment, and status updates.
/// </summary>
public interface IIdentityService
{
    /// <summary>
    /// Extracts the unique User ID from the current user claims.
    /// </summary>
    Guid GetUserIdFromClaims(ClaimsPrincipal user);

    /// <summary>
    /// Retrieves the Person ID associated with the current user claims.
    /// </summary>
    Task<Guid> GetPersonIdFromClaimsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the National Number associated with the current user claims.
    /// </summary>
    Task<string?> GetNationalNumberFromClaimsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new user account linked to a Person record in the Civil Registry.
    /// </summary>
    Task<CreateUserResultModel> CreateUserAsync(
        Guid personId,
        string nationalNumber,
        string email,
        string phoneNumber,
        string password,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a user already exists with the given email address.
    /// </summary>
    Task<bool> UserExistsWithEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks if a user already exists with the given National Number.
    /// </summary>
    Task<bool> UserExistsWithNationalNumberAsync(string nationalNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates user credentials and retrieves basic login information if successful.
    /// </summary>
    Task<UserLoginInfoModel?> CheckUserExistAsync(
        string nationalNumber,
        string password,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the unique User ID associated with a National Number.
    /// </summary>
    Task<Guid?> GetUserIdByNationalNumberAsync(string nationalNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the unique User ID associated with a Person ID in Civil Registry.
    /// </summary>
    Task<Guid?> GetUserIdByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves contact details (Email, Phone) and linked Person ID for a given User ID.
    /// </summary>
    Task<(Guid PersonId, string Email, string PhoneNumber)?> GetUserContactAndPersonIdAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a user's account status is currently Active.
    /// </summary>
    Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves the current <see cref="AccountStatus"/> of a specified user, or <c>null</c> if not found.
    /// </summary>
    Task<AccountStatus?> GetAccountStatusAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Assigns specified roles to a user account.
    /// </summary>
    Task<bool> AssignUserRolesAsync(Guid userId, string[] roles, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a specified role from a user account.
    /// </summary>
    Task<bool> RemoveUserRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default);

    /// <summary>
    /// Resets a user's password with a new password string.
    /// </summary>
    Task<bool> ResetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the list of roles assigned to a specified user.
    /// </summary>
    Task<IList<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether at least one other active SuperAdmin user exists besides the specified user.
    /// </summary>
    Task<bool> HasOtherActiveSuperAdminAsync(Guid excludeUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes a user's account status (Active, Deactivated, Suspended).
    /// </summary>
    Task<bool> ChangeAccountStatusAsync(Guid userId, AccountStatus status, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves user account details for a specified Person ID.
    /// </summary>
    Task<UserAccountDetailsModel?> GetUserAccountDetailsByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves all registered application user accounts.
    /// </summary>
    Task<List<Huwiyati.Application.Authentication.DTOs.RegisteredUserAccountDto>> GetAllUserAccountsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Verifies whether the provided password matches the user's current password.
    /// </summary>
    Task<bool> VerifyUserPasswordAsync(Guid userId, string password, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the email address for a user in ASP.NET Core Identity.
    /// </summary>
    Task<bool> ChangeEmailAsync(Guid userId, string newEmail, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes the phone number for a user in ASP.NET Core Identity.
    /// </summary>
    Task<bool> ChangePhoneNumberAsync(Guid userId, string newPhoneNumber, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates unverified citizen account details (Email, Phone, Password) before activation.
    /// </summary>
    Task<bool> UpdateUnverifiedAccountAsync(Guid userId, string newEmail, string phoneNumber, string newPassword, CancellationToken cancellationToken = default);
}
