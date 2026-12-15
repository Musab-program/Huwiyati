namespace Huwiyati.Application.Documents.Passport.Commands;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Documents.Passport.DTOs;
using Huwiyati.Domain.Entities.Documents;
using Huwiyati.Domain.Enums;

using Huwiyati.Domain.Events.Passport;

/// <summary>
/// Handles renewing passports within the permitted 6-month pre-expiry window.
/// </summary>
public class RenewPassportHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;
    private readonly IQRCodeService _qrCodeService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IDomainEventHandler<PassportRenewedEvent> _passportRenewedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="RenewPassportHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="documentNumberGenerator">The generator for official passport numbers.</param>
    /// <param name="qrCodeService">The QR code payload generation service.</param>
    /// <param name="fileStorageService">The file storage service for photo management.</param>
    /// <param name="passportRenewedEventHandler">The domain event handler for passport renewal notifications.</param>
    public RenewPassportHandler(
        IApplicationDbContext context,
        IDocumentNumberGenerator documentNumberGenerator,
        IQRCodeService qrCodeService,
        IFileStorageService fileStorageService,
        IDomainEventHandler<PassportRenewedEvent> passportRenewedEventHandler)
    {
        _context = context;
        _documentNumberGenerator = documentNumberGenerator;
        _qrCodeService = qrCodeService;
        _fileStorageService = fileStorageService;
        _passportRenewedEventHandler = passportRenewedEventHandler;
    }

    /// <summary>
    /// Verifies 180-day renewal eligibility, marks previous active passport as expired, generates new number, and creates a 6-year passport.
    /// </summary>
    /// <param name="command">The command carrying citizen identifier and renewal parameters.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> containing the renewed <see cref="PassportDto"/>.</returns>
    public async Task<ApiResponse<PassportDto>> RenewAsync(
        RenewPassportCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Validate Immigration & Passports Issuing Branch
        var branchResult = await _context.ValidateImmigrationBranchAsync(command.IssuingBranchId, cancellationToken);
        if (!branchResult.IsValid)
        {
            return ApiResponse<PassportDto>.Failure(branchResult.ErrorMessage, statusCode: branchResult.StatusCode);
        }

        // 2. Fetch Person by National Number
        var person = await _context.Persons
            .FirstOrDefaultAsync(p => p.NationalNumber == command.NationalNumber, cancellationToken);

        if (person == null)
        {
            return ApiResponse<PassportDto>.Failure(
                "No person record found with the provided National Number.", statusCode: 404);
        }

        if (person.PersonStatus == PersonStatus.Deceased)
        {
            return ApiResponse<PassportDto>.Failure(
                "Cannot renew a passport for a deceased citizen.", statusCode: 400);
        }

        // 3. Find existing Active Passport
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var activePassport = await _context.Passports
            .FirstOrDefaultAsync(p => p.PersonId == person.Id && p.Status == PassportStatus.Active, cancellationToken);

        if (activePassport != null)
        {
            var daysRemaining = activePassport.ExpiryDate.DayNumber - today.DayNumber;

            // Disallow renewal if remaining valid days is strictly more than 6 months (180 days)
            if (daysRemaining > 180)
            {
                return ApiResponse<PassportDto>.Failure(
                    $"Passport cannot be renewed yet. Renewal is only permitted within 6 months (180 days) prior to expiry date. Remaining valid days: {daysRemaining}.",
                    statusCode: 400);
            }

            // Mark active passport as Expired upon issuing the new renewed passport
            activePassport.Status = PassportStatus.Expired;
        }

        // 4. Update photo if provided (deleting old image file) and ensure citizen has a portrait photo
        var photoError = await person.ApplyAndEnsurePhotoAsync(
            command.PhotoUrl,
            _fileStorageService,
            "Personal photo is required to renew a Passport because no existing photo was found for this citizen.",
            cancellationToken);

        if (photoError != null)
        {
            return ApiResponse<PassportDto>.Failure(photoError, statusCode: 400);
        }

        // 5. Calculate new dates (Issue = Today, Expiry = Today + 6 years)
        var newIssueDate = today;
        var newExpiryDate = newIssueDate.AddYears(6);

        // 6. Generate NEW Passport Number with service code "05"
        var newPassportNumber = await _documentNumberGenerator.GeneratePassportNumberAsync(command.IssuingBranchId, cancellationToken);

        // 7. Instantiate NEW Passport Entity
        var newPassport = new Passport
        {
            PersonId = person.Id,
            IssuingBranchId = command.IssuingBranchId,
            PassportNumber = newPassportNumber,
            PassportType = command.PassportType ?? activePassport?.PassportType ?? PassportType.Regular,
            IssueDate = newIssueDate,
            ExpiryDate = newExpiryDate,
            QrCodePayload = _qrCodeService.GenerateVerificationToken(),
            Status = PassportStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _context.Passports.AddAsync(newPassport, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 8. Trigger Domain Event to create notification asynchronously/decoupled
        await _passportRenewedEventHandler.HandleAsync(
            new PassportRenewedEvent(person.Id, newPassport.PassportNumber, newPassport.ExpiryDate), cancellationToken);

        // 8. Map response DTO
        var responseDto = new PassportDto
        {
            Id = newPassport.Id,
            PersonId = person.Id,
            PersonFullName = $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim(),
            NationalNumber = person.NationalNumber,
            PhotoUrl = person.PhotoUrl,
            PassportNumber = newPassport.PassportNumber,
            PassportType = newPassport.PassportType,
            IssueDate = newPassport.IssueDate,
            ExpiryDate = newPassport.ExpiryDate,
            QrCodePayload = newPassport.QrCodePayload,
            Status = newPassport.Status,
            IssuingBranchId = branchResult.BranchId,
            IssuingBranchName = branchResult.BranchName,
            CreatedAt = newPassport.CreatedAt
        };

        return ApiResponse<PassportDto>.Success(
            responseDto, message: "Passport renewed successfully with a new 6-year validity.", statusCode: 200);
    }
}
