namespace Huwiyati.Infrastructure.Identity;

using System.Security.Claims;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Constants;
using Huwiyati.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Implementation of IIdentityService providing identity management operations backed by ASP.NET Core Identity.
/// </summary>
public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Initializes a new instance of the <see cref="IdentityService"/> class.
    /// </summary>
    /// <param name="userManager">The ASP.NET Core identity user manager.</param>
    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    /// <summary>
    /// Extracts the unique User ID from the current user claims.
    /// </summary>
    public Guid GetUserIdFromClaims(ClaimsPrincipal user)
    {
        if (user == null) return Guid.Empty;
        var userIdClaim = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? user.FindFirst("sub")?.Value;
        return Guid.TryParse(userIdClaim, out var id) ? id : Guid.Empty;
    }

    /// <summary>
    /// Retrieves the Person ID associated with the current user claims.
    /// </summary>
    public async Task<Guid> GetPersonIdFromClaimsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var userId = GetUserIdFromClaims(user);
        if (userId == Guid.Empty) return Guid.Empty;

        var appUser = await _userManager.FindByIdAsync(userId.ToString());
        return appUser?.PersonId ?? Guid.Empty;
    }

    /// <summary>
    /// Retrieves the National Number associated with the current user claims.
    /// </summary>
    public async Task<string?> GetNationalNumberFromClaimsAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var userId = GetUserIdFromClaims(user);
        if (userId == Guid.Empty) return null;

        var appUser = await _userManager.FindByIdAsync(userId.ToString());
        return appUser?.UserName;
    }

    /// <summary>
    /// Checks if a user already exists with the specified email.
    /// </summary>
    public async Task<bool> UserExistsWithEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null;
    }

    /// <summary>
    /// Checks if a user already exists with the specified National Number.
    /// </summary>
    public async Task<bool> UserExistsWithNationalNumberAsync(string nationalNumber, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(nationalNumber);
        return user != null;
    }

    /// <summary>
    /// Creates a new user account linked to a Person ID and assigns the default Citizen role.
    /// </summary>
    public async Task<CreateUserResultModel> CreateUserAsync(
        Guid personId,
        string nationalNumber,
        string email,
        string phoneNumber,
        string password,
        CancellationToken cancellationToken = default)
    {
        var user = new ApplicationUser
        {
            PersonId = personId,
            UserName = nationalNumber,
            Email = email,
            PhoneNumber = phoneNumber,
            Status = AccountStatus.PendingActivation,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            return new CreateUserResultModel
            {
                Succeeded = false,
                Errors = result.Errors.Select(e => e.Description).ToList()
            };
        }
        await _userManager.AddToRoleAsync(user, AppRoles.Citizen);

        return new CreateUserResultModel
        {
            Succeeded = true,
            UserId = user.Id
        };
    }

    /// <summary>
    /// Validates user credentials (National Number and Password) and returns login metadata.
    /// </summary>
    public async Task<UserLoginInfoModel?> CheckUserExistAsync(string nationalNumber, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(nationalNumber);
        if (user == null)
        {
            return null;
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);
        if (!isPasswordValid)
        {
            return null;
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new UserLoginInfoModel
        {
            Succeeded = true,
            UserId = user.Id,
            PersonId = user.PersonId,
            Email = user.Email ?? string.Empty,
            AccountStatus = user.Status.ToString(),
            Roles = roles.ToList()
        };
    }

    /// <summary>
    /// Finds the User ID for a user identified by their National Number.
    /// </summary>
    public async Task<Guid?> GetUserIdByNationalNumberAsync(string nationalNumber, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByNameAsync(nationalNumber);
        return user?.Id;
    }

    /// <summary>
    /// Finds the User ID for a user identified by their Person ID.
    /// </summary>
    public async Task<Guid?> GetUserIdByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PersonId == personId, cancellationToken);
        return user?.Id;
    }

    /// <summary>
    /// Retrieves contact details (Email, Phone) and Person ID for a specified user.
    /// </summary>
    public async Task<(Guid PersonId, string Email, string PhoneNumber)?> GetUserContactAndPersonIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return null;
        var email = !string.IsNullOrWhiteSpace(user.Email) ? user.Email : string.Empty;
        return (user.PersonId, email, user.PhoneNumber ?? string.Empty);
    }

    /// <summary>
    /// Verifies if a user's account status is currently Active.
    /// </summary>
    public async Task<bool> IsUserActiveAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user != null && user.Status == AccountStatus.Active;
    }

    /// <summary>
    /// Retrieves the current <see cref="AccountStatus"/> of the specified user, or <c>null</c> if not found.
    /// </summary>
    public async Task<AccountStatus?> GetAccountStatusAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user?.Status;
    }

    /// <summary>
    /// Assigns a set of roles to a specified user account.
    /// </summary>
    public async Task<bool> AssignUserRolesAsync(Guid userId, string[] roles, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        foreach (var role in roles)
        {
            if (!await _userManager.IsInRoleAsync(user, role))
            {
                await _userManager.AddToRoleAsync(user, role);
            }
        }

        return true;
    }

    /// <summary>
    /// Removes a specific role from a user account.
    /// </summary>
    public async Task<bool> RemoveUserRoleAsync(Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        if (await _userManager.IsInRoleAsync(user, role))
        {
            await _userManager.RemoveFromRoleAsync(user, role);
        }

        return true;
    }

    /// <summary>
    /// Resets the password for a specified user ID.
    /// </summary>
    public async Task<bool> ResetPasswordAsync(Guid userId, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;
        var removeResult = await _userManager.RemovePasswordAsync(user);
        if (!removeResult.Succeeded && user.PasswordHash != null) return false;
        var addResult = await _userManager.AddPasswordAsync(user, newPassword);
        return addResult.Succeeded;
    }

    /// <summary>
    /// Gets all roles assigned to a specified user.
    /// </summary>
    public async Task<IList<string>> GetUserRolesAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
        {
            return new List<string>();
        }

        return await _userManager.GetRolesAsync(user);
    }

    /// <summary>
    /// Updates the AccountStatus enum value (Active, Deactivated, Suspended) for a user.
    /// </summary>
    public async Task<bool> ChangeAccountStatusAsync(Guid userId, AccountStatus status, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        user.Status = status;
        if (status == AccountStatus.Active && user.ActivatedAt == null)
        {
            user.ActivatedAt = DateTime.UtcNow;
        }
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    /// <summary>
    /// Retrieves user account details for a specified Person ID.
    /// </summary>
    public async Task<UserAccountDetailsModel?> GetUserAccountDetailsByPersonIdAsync(Guid personId, CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .AsNoTracking()
            .Where(u => u.PersonId == personId)
            .Select(u => new UserAccountDetailsModel
            {
                UserId = u.Id,
                PersonId = u.PersonId,
                Email = u.Email ?? string.Empty,
                PhoneNumber = u.PhoneNumber ?? string.Empty,
                Status = u.Status,
                CreatedAt = u.CreatedAt,
                ActivatedAt = u.ActivatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves all registered application user accounts.
    /// </summary>
    public async Task<List<Huwiyati.Application.Authentication.DTOs.RegisteredUserAccountDto>> GetAllUserAccountsAsync(CancellationToken cancellationToken = default)
    {
        return await _userManager.Users
            .AsNoTracking()
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new Huwiyati.Application.Authentication.DTOs.RegisteredUserAccountDto
            {
                UserId = u.Id,
                PersonId = u.PersonId,
                NationalNumber = u.Person != null ? u.Person.NationalNumber : (u.UserName ?? string.Empty),
                FullName = u.Person != null ? $"{u.Person.FirstName} {u.Person.FatherName} {u.Person.GrandfatherName} {u.Person.FamilyName}".Trim() : string.Empty,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                Status = u.Status,
                CreatedAt = u.CreatedAt,
                ActivatedAt = u.ActivatedAt
            })
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Verifies whether the provided password matches the user's current password.
    /// </summary>
    public async Task<bool> VerifyUserPasswordAsync(Guid userId, string password, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;
        return await _userManager.CheckPasswordAsync(user, password);
    }

    /// <summary>
    /// Changes the email address for a user in ASP.NET Core Identity.
    /// </summary>
    public async Task<bool> ChangeEmailAsync(Guid userId, string newEmail, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        user.Email = newEmail;
        user.NormalizedEmail = newEmail.ToUpperInvariant();
        user.EmailConfirmed = true;

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    /// <summary>
    /// Changes the phone number for a user in ASP.NET Core Identity.
    /// </summary>
    public async Task<bool> ChangePhoneNumberAsync(Guid userId, string newPhoneNumber, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        user.PhoneNumber = newPhoneNumber;
        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    /// <summary>
    /// Updates unverified citizen account details (Email, Phone, Password) before activation.
    /// </summary>
    public async Task<bool> UpdateUnverifiedAccountAsync(Guid userId, string newEmail, string phoneNumber, string newPassword, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null) return false;

        user.Email = newEmail;
        user.NormalizedEmail = newEmail.ToUpperInvariant();
        user.PhoneNumber = phoneNumber;

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var hasPassword = await _userManager.HasPasswordAsync(user);
            if (hasPassword)
            {
                await _userManager.RemovePasswordAsync(user);
            }
            await _userManager.AddPasswordAsync(user, newPassword);
        }

        var result = await _userManager.UpdateAsync(user);
        return result.Succeeded;
    }

    /// <summary>
    /// Checks whether at least one other active SuperAdmin user exists besides the specified user.
    /// </summary>
    public async Task<bool> HasOtherActiveSuperAdminAsync(Guid excludeUserId, CancellationToken cancellationToken = default)
    {
        var superAdmins = await _userManager.GetUsersInRoleAsync(AppRoles.SuperAdmin);
        return superAdmins.Any(u => u.Id != excludeUserId && u.Status == AccountStatus.Active);
    }
}
