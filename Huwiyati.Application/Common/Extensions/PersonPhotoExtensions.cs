namespace Huwiyati.Application.Common.Extensions;

using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Entities.CivilRegistry;

/// <summary>
/// Provides shared helper methods for updating and validating citizen biometric portrait photos.
/// </summary>
public static class PersonPhotoExtensions
{
    private const int PhotoValidityYears = 5;
    private const int PhotoValidityMonths = 6;
    private const string ExpiredPhotoErrorMessage =
        "Citizen's personal photo is older than 5 years and 6 months and must be updated. Please upload a new photo.";

    /// <summary>
    /// Updates <see cref="Person.PhotoUrl"/> and <see cref="Person.PhotoUpdatedAt"/> when a new non-empty photo URL
    /// differs from the stored one, deleting any replaced photo file.
    /// </summary>
    /// <param name="person">The target person entity.</param>
    /// <param name="newPhotoUrl">The optional new photo URL submitted in the command.</param>
    /// <param name="fileStorageService">The file storage service used to delete replaced photos.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    public static async Task ApplyPhotoUpdateAsync(
        this Person person,
        string? newPhotoUrl,
        IFileStorageService fileStorageService,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(newPhotoUrl))
        {
            return;
        }

        var trimmedPhotoUrl = newPhotoUrl.Trim();
        if (!string.Equals(person.PhotoUrl, trimmedPhotoUrl, StringComparison.Ordinal))
        {
            if (!string.IsNullOrWhiteSpace(person.PhotoUrl))
            {
                await fileStorageService.DeletePhotoAsync(person.PhotoUrl, cancellationToken);
            }

            person.PhotoUrl = trimmedPhotoUrl;
            person.PhotoUpdatedAt = DateTime.UtcNow;
        }
    }

    /// <summary>
    /// Determines whether the citizen's stored portrait photo has exceeded the maximum allowed validity of 5 years and 6 months.
    /// Falls back temporarily to <see cref="Person.CreatedAt"/> for legacy records without <see cref="Person.PhotoUpdatedAt"/>.
    /// </summary>
    /// <param name="person">The target person entity.</param>
    /// <returns><c>true</c> if the photo age has reached or exceeded the validity window; otherwise <c>false</c>.</returns>
    public static bool IsPhotoExpired(this Person person)
    {
        var referenceDate = person.PhotoUpdatedAt ?? person.CreatedAt;
        if (referenceDate == default)
        {
            return false;
        }

        return referenceDate.AddYears(PhotoValidityYears).AddMonths(PhotoValidityMonths) <= DateTime.UtcNow;
    }

    /// <summary>
    /// Applies a new photo if provided, verifies that the citizen possesses a portrait photo,
    /// and ensures the photo has not exceeded the maximum validity period of 5 years and 6 months.
    /// </summary>
    /// <param name="person">The target person entity.</param>
    /// <param name="newPhotoUrl">The optional new photo URL submitted in the command.</param>
    /// <param name="fileStorageService">The file storage service used to delete replaced photos.</param>
    /// <param name="missingPhotoErrorMessage">The error message returned when no photo exists.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns><c>null</c> if a valid, non-expired photo exists; otherwise, the validation error message.</returns>
    public static async Task<string?> ApplyAndEnsurePhotoAsync(
        this Person person,
        string? newPhotoUrl,
        IFileStorageService fileStorageService,
        string missingPhotoErrorMessage,
        CancellationToken cancellationToken = default)
    {
        await person.ApplyPhotoUpdateAsync(newPhotoUrl, fileStorageService, cancellationToken);

        if (string.IsNullOrWhiteSpace(person.PhotoUrl))
        {
            return missingPhotoErrorMessage;
        }

        if (person.IsPhotoExpired())
        {
            return ExpiredPhotoErrorMessage;
        }

        return null;
    }
}
