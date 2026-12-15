namespace Huwiyati.Application.Authentication.Commands;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Entities.Authentication;
using Huwiyati.Domain.Enums;

/// <summary>
/// Command to request a refreshed JWT token pair using an expired access token and valid refresh token.
/// </summary>
/// <param name="Token">The expired or current JWT access token string.</param>
/// <param name="RefreshToken">The active refresh token string.</param>
public record RefreshTokenCommand(string Token, string RefreshToken);

/// <summary>
/// Handles token refresh requests using the refresh token rotation pattern to securely issue new access and refresh tokens.
/// </summary>
public class RefreshTokenHandler
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;
    private readonly IIdentityService _identityService;

    /// <summary>
    /// Initializes a new instance of the <see cref="RefreshTokenHandler"/> class.
    /// </summary>
    /// <param name="context">The database context instance.</param>
    /// <param name="tokenService">The token generation service.</param>
    /// <param name="identityService">The identity management service.</param>
    public RefreshTokenHandler(
        IApplicationDbContext context,
        ITokenService tokenService,
        IIdentityService identityService)
    {
        _context = context;
        _tokenService = tokenService;
        _identityService = identityService;
    }

    /// <summary>
    /// Validates the refresh token, revokes it, and issues a newly rotated token pair.
    /// </summary>
    /// <param name="request">The refresh token command payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>An API response with the new token model.</returns>
    public async Task<ApiResponse<GenerateTokenModel>> HandleAsync(RefreshTokenCommand request, CancellationToken cancellationToken = default)
    {
        // Step 1: Retrieve the refresh token record from database without AsNoTracking to allow automatic change tracking
        var storedRefreshToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken);

        // Step 2: Validate token existence, usage status, and revocation state
        if (storedRefreshToken == null || storedRefreshToken.IsUsed || storedRefreshToken.IsRevoked)
        {
            return ApiResponse<GenerateTokenModel>.Failure("Invalid, used, or revoked refresh token.", statusCode: 400);
        }

        // Step 3: Verify token expiration timestamp
        if (storedRefreshToken.ExpiryDate < DateTime.UtcNow)
        {
            return ApiResponse<GenerateTokenModel>.Failure("Refresh token has expired. Please log in again.", statusCode: 400);
        }

        // Step 3.1: Verify account is still Active before rotating tokens
        var accountStatus = await _identityService.GetAccountStatusAsync(storedRefreshToken.UserId, cancellationToken);
        if (accountStatus != AccountStatus.Active)
        {
            storedRefreshToken.IsRevoked = true;
            await _context.SaveChangesAsync(cancellationToken);
            return ApiResponse<GenerateTokenModel>.Failure("Account is not active or has been suspended.", statusCode: 403);
        }

        // Step 4: Retrieve user contact and linked Person ID
        var userContact = await _identityService.GetUserContactAndPersonIdAsync(storedRefreshToken.UserId, cancellationToken);
        if (userContact == null)
        {
            return ApiResponse<GenerateTokenModel>.Failure("Associated user account was not found.", statusCode: 404);
        }

        // Step 5: Retrieve Person entity to check vital status and extract National Number and Full Name
        var person = await _context.Persons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == userContact.Value.PersonId, cancellationToken);

        if (person?.PersonStatus == PersonStatus.Deceased)
        {
            storedRefreshToken.IsRevoked = true;
            await _context.SaveChangesAsync(cancellationToken);
            return ApiResponse<GenerateTokenModel>.Failure("Access Denied: Account owner is registered as deceased.", statusCode: 403);
        }

        // Step 6: Mark old refresh token as used (EF Core ChangeTracker automatically detects this property modification)
        storedRefreshToken.IsUsed = true;

        var fullName = person != null
            ? string.Join(" ", new[] { person.FirstName, person.FatherName, person.GrandfatherName, person.FamilyName }.Where(s => !string.IsNullOrWhiteSpace(s)))
            : string.Empty;
        var nationalNumber = person?.NationalNumber ?? string.Empty;

        // Step 7: Retrieve user roles
        var roles = await _identityService.GetUserRolesAsync(storedRefreshToken.UserId, cancellationToken);

        // Step 8: Generate new AccessToken and new RefreshToken pair (Token Rotation Pattern)
        var newTokenModel = _tokenService.GenerateToken(
            storedRefreshToken.UserId,
            nationalNumber,
            fullName,
            "Active",
            roles);

        // Step 9: Create and persist the new refresh token record in database
        var newRefreshToken = new RefreshToken
        {
            UserId = storedRefreshToken.UserId,
            Token = newTokenModel.RefreshToken,
            JwtId = Guid.NewGuid().ToString(),
            ExpiryDate = newTokenModel.RefreshTokenExpiration,
            IsUsed = false,
            IsRevoked = false
        };

        await _context.RefreshTokens.AddAsync(newRefreshToken, cancellationToken);

        // Step 10: Save changes to persist both updated state of old token and insertion of new refresh token
        await _context.SaveChangesAsync(cancellationToken);

        return ApiResponse<GenerateTokenModel>.Success(newTokenModel, "Token refreshed successfully.", statusCode: 200);
    }
}
