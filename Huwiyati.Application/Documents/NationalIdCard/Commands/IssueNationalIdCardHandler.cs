namespace Huwiyati.Application.Documents.NationalIdCard.Commands;

using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Documents.BirthCertificate.DTOs;
using Huwiyati.Application.Documents.NationalIdCard.DTOs;
using Huwiyati.Domain.Entities.CivilRegistry;
using Huwiyati.Domain.Entities.Documents;
using Huwiyati.Domain.Enums;
using Microsoft.EntityFrameworkCore;

using Huwiyati.Domain.Events.Documents;

/// <summary>
/// Handles business logic for issuing a new National ID Card for an existing or newly registered citizen.
/// </summary>
public class IssueNationalIdCardHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;
    private readonly IQRCodeService _qrCodeService;
    private readonly IFileStorageService _fileStorageService;
    private readonly IDomainEventHandler<NationalIdCardIssuedEvent> _nationalIdCardIssuedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueNationalIdCardHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="documentNumberGenerator">The generator for official document and national numbers.</param>
    /// <param name="qrCodeService">The QR code payload generation service.</param>
    /// <param name="fileStorageService">The file storage service for photo management.</param>
    /// <param name="nationalIdCardIssuedEventHandler">The domain event handler for card issuance notifications.</param>
    public IssueNationalIdCardHandler(
        IApplicationDbContext context,
        IDocumentNumberGenerator documentNumberGenerator,
        IQRCodeService qrCodeService,
        IFileStorageService fileStorageService,
        IDomainEventHandler<NationalIdCardIssuedEvent> nationalIdCardIssuedEventHandler)
    {
        _context = context;
        _documentNumberGenerator = documentNumberGenerator;
        _qrCodeService = qrCodeService;
        _fileStorageService = fileStorageService;
        _nationalIdCardIssuedEventHandler = nationalIdCardIssuedEventHandler;
    }

    /// <summary>
    /// Validates branch, resolves or creates citizen record, creates card with 10-year validity, and triggers domain event.
    /// </summary>
    /// <param name="command">The command carrying citizen and issuance parameters.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> containing the issued <see cref="NationalIdCardDto"/>.</returns>
    public async Task<ApiResponse<NationalIdCardDto>> IssueAsync(
        IssueNationalIdCardCommand command,
        CancellationToken cancellationToken = default)
    {
        
        // 1. Validate Civil Registry Issuing Branch via central extension method
        var branchResult = await _context.ValidateCivilRegistryBranchAsync(command.IssuingBranchId, cancellationToken);
        if (!branchResult.IsValid)
        {
            return ApiResponse<NationalIdCardDto>.Failure(branchResult.ErrorMessage, statusCode: branchResult.StatusCode);
        }

        Person person;

        // 2. Case A: Person exists by PersonId
        if (command.PersonId.HasValue)
        {
            var existingPerson = await _context.Persons
                .FirstOrDefaultAsync(p => p.Id == command.PersonId.Value, cancellationToken);

            if (existingPerson == null)
            {
                return ApiResponse<NationalIdCardDto>.Failure(
                    "Person with the provided ID was not found.", statusCode: 404);
            }

            if (existingPerson.PersonStatus == PersonStatus.Deceased)
            {
                return ApiResponse<NationalIdCardDto>.Failure(
                    "Cannot issue a national ID card for a deceased citizen.", statusCode: 400);
            }

            person = existingPerson;
        }
        else // Case B: Create new Person and Generate 11-digit National Number
        {
            var generatedNationalNumber = await _documentNumberGenerator.GenerateNationalNumberAsync(command.IssuingBranchId, cancellationToken);

            person = new Person
            {
                NationalNumber = generatedNationalNumber,
                FirstName = command.FirstName!,
                FatherName = command.FatherName!,
                GrandfatherName = command.GrandfatherName!,
                FamilyName = command.FamilyName!,
                DateOfBirth = command.DateOfBirth!.Value,
                PlaceOfBirth = command.PlaceOfBirth!,
                Gender = command.Gender!.Value,
                Nationality = command.Nationality ?? "Yemeni",
                MaritalStatus = command.MaritalStatus ?? MaritalStatus.Single,
                Governorate = command.Governorate!,
                District = command.District!,
                AddressDetails = command.AddressDetails!,
                BloodGroup = command.BloodGroup!.Value,
                PersonStatus = PersonStatus.Active
            };

            await _context.Persons.AddAsync(person, cancellationToken);
        }

        // 3. Ensure person does not already have an Active National ID Card
        var activeCardExists = await _context.NationalIdCards
            .AnyAsync(c => c.PersonId == person.Id && c.Status == NationalIdCardStatus.Active, cancellationToken);

        if (activeCardExists)
        {
            return ApiResponse<NationalIdCardDto>.Failure(
                "This person already possesses an active National ID Card.", statusCode: 400);
        }

        // 3.1 Update PhotoUrl if provided and ensure citizen has a portrait photo before issuing
        var photoError = await person.ApplyAndEnsurePhotoAsync(
            command.PhotoUrl,
            _fileStorageService,
            "Personal photo is required to issue a National ID Card because no existing photo was found for this citizen.",
            cancellationToken);

        if (photoError != null)
        {
            return ApiResponse<NationalIdCardDto>.Failure(photoError, statusCode: 400);
        }

        // 4. Calculate IssueDate (default Today) and ExpiryDate (fixed +10 years automatically)
        var issueDate = command.IssueDate ?? DateOnly.FromDateTime(DateTime.UtcNow);
        var expiryDate = issueDate.AddYears(10);

        // 5. Create NationalIdCard entity (Id generated via BaseEntity Guid.CreateVersion7())
        var card = new NationalIdCard
        {
            PersonId = person.Id,
            IssuingBranchId = command.IssuingBranchId,
            IssueDate = issueDate,
            ExpiryDate = expiryDate,
            QrCodePayload = _qrCodeService.GenerateVerificationToken(),
            Status = NationalIdCardStatus.Active,
            CreatedAt = DateTime.UtcNow,
        };

        await _context.NationalIdCards.AddAsync(card, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        // 5.1 Trigger Domain Event to notify citizen
        var idEvent = new NationalIdCardIssuedEvent(person.Id, person.NationalNumber);
        await _nationalIdCardIssuedEventHandler.HandleAsync(idEvent, cancellationToken);

        // 6. Map to DTO and return response
        var responseDto = new NationalIdCardDto
        {
            Id = card.Id,
            PersonId = person.Id,
            NationalNumber = person.NationalNumber,
            FullName = $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim(),
            PhotoUrl = person.PhotoUrl,
            IssuingBranchId = branchResult.BranchId,
            BranchName = branchResult.BranchName,
            IssueDate = card.IssueDate,
            ExpiryDate = card.ExpiryDate,
            QrCodePayload = card.QrCodePayload,
            Status = card.Status.ToString(),
            CreatedAt = card.CreatedAt
        };

        return ApiResponse<NationalIdCardDto>.Success(
            responseDto, message: "National ID Card issued successfully.", statusCode: 201);
    }
}