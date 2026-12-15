namespace Huwiyati.Application.Authentication.Commands;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Authentication.DTOs;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Models;
using Huwiyati.Domain.Entities.CivilRegistry;
using Huwiyati.Domain.Enums;

/// <summary>
/// Shared helper methods for resolving citizen registry and identity records during administrative account lifecycle operations.
/// </summary>
internal static class CitizenAccountManagementHelper
{
    internal static async Task<(Person? Person, UserAccountDetailsModel? UserDetails, ApiResponse<CitizenAccountStatusDto>? Error)> ResolveRegisteredCitizenAccountAsync(
        IApplicationDbContext context,
        IIdentityService identityService,
        string nationalNumber,
        string deceasedErrorMessage,
        CancellationToken cancellationToken)
    {
        var trimmedNationalNumber = nationalNumber.Trim();

        var person = await context.Persons
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.NationalNumber == trimmedNationalNumber, cancellationToken);

        if (person == null)
        {
            return (null, null, ApiResponse<CitizenAccountStatusDto>.Failure(
                "No person record found in Civil Registry with this National Number.",
                statusCode: 404));
        }

        if (person.PersonStatus == PersonStatus.Deceased)
        {
            return (null, null, ApiResponse<CitizenAccountStatusDto>.Failure(
                deceasedErrorMessage,
                statusCode: 400));
        }

        var userDetails = await identityService.GetUserAccountDetailsByPersonIdAsync(person.Id, cancellationToken);
        if (userDetails == null)
        {
            return (null, null, ApiResponse<CitizenAccountStatusDto>.Failure(
                "The citizen has not registered an online account in Huwiyati app yet.",
                statusCode: 400));
        }

        return (person, userDetails, null);
    }

    internal static CitizenAccountStatusDto BuildStatusDto(
        Person person,
        UserAccountDetailsModel userDetails,
        AccountStatus status,
        DateTime? activatedAt)
    {
        var fullName = $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim();

        return new CitizenAccountStatusDto
        {
            PersonId = person.Id,
            PersonFullName = fullName,
            NationalNumber = person.NationalNumber,
            HasRegisteredAccount = true,
            UserId = userDetails.UserId,
            Email = userDetails.Email,
            PhoneNumber = userDetails.PhoneNumber,
            Status = status,
            CreatedAt = userDetails.CreatedAt,
            ActivatedAt = activatedAt
        };
    }
}
