namespace Huwiyati.Application.Documents.DeathCertificate.Commands;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Common.Extensions;
using Huwiyati.Domain.Constants;
using Huwiyati.Domain.Entities.Documents;
using Huwiyati.Domain.Enums;
using Huwiyati.Application.Documents.DeathCertificate.DTOs;

using Huwiyati.Domain.Events.Documents;

/// <summary>
/// Handles registering citizen deaths, updating person and family statuses, and issuing official death certificates.
/// </summary>
public class IssueDeathCertificateHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IDocumentNumberGenerator _documentNumberGenerator;
    private readonly IQRCodeService _qrCodeService;
    private readonly IIdentityService _identityService;
    private readonly IDomainEventHandler<DeathCertificateIssuedEvent> _deathCertificateIssuedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDeathCertificateHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="documentNumberGenerator">The generator for official document numbers.</param>
    /// <param name="qrCodeService">The QR code payload generation service.</param>
    /// <param name="identityService">The identity management service.</param>
    /// <param name="deathCertificateIssuedEventHandler">The domain event handler for death certificate issuance notifications.</param>
    public IssueDeathCertificateHandler(
        IApplicationDbContext context,
        IDocumentNumberGenerator documentNumberGenerator,
        IQRCodeService qrCodeService,
        IIdentityService identityService,
        IDomainEventHandler<DeathCertificateIssuedEvent> deathCertificateIssuedEventHandler)
    {
        _context = context;
        _documentNumberGenerator = documentNumberGenerator;
        _qrCodeService = qrCodeService;
        _identityService = identityService;
        _deathCertificateIssuedEventHandler = deathCertificateIssuedEventHandler;
    }

    /// <summary>
    /// Validates hospital and civil registry branches, marks the person and family members as deceased, and creates the death certificate.
    /// </summary>
    /// <param name="command">The command carrying deceased citizen and death report information.</param>
    /// <param name="cancellationToken">A token to observe while waiting for the operation to complete.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> containing the issued <see cref="DeathCertificateDto"/>.</returns>
    public async Task<ApiResponse<DeathCertificateDto>> IssueAsync(
        IssueDeathCertificateCommand command,
        CancellationToken cancellationToken = default)
    {
        // 1. Verify Hospital Branch exists and belongs to a valid Hospital organization
        var hospitalBranch = await _context.OrganizationBranches
            .AsNoTracking()
            .Where(b => b.Id == command.HospitalBranchId && b.IsActive)
            .Select(b => new { b.Id, b.BranchName, OrgName = b.Organization.Name })
            .FirstOrDefaultAsync(cancellationToken);

        if (hospitalBranch == null)
        {
            return ApiResponse<DeathCertificateDto>.Failure(
                "Specified hospital branch was not found or is inactive.", statusCode: 404);
        }

        // 2. Validate Civil Registry Issuing Branch via central extension method
        var branchResult = await _context.ValidateCivilRegistryBranchAsync(command.IssuingBranchId, cancellationToken);
        if (!branchResult.IsValid)
        {
            return ApiResponse<DeathCertificateDto>.Failure(branchResult.ErrorMessage, statusCode: branchResult.StatusCode);
        }

        // 3. Retrieve Person by National Number and verify existence and status
        var person = await _context.Persons
            .FirstOrDefaultAsync(p => p.NationalNumber == command.NationalNumber, cancellationToken);

        if (person == null)
        {
            return ApiResponse<DeathCertificateDto>.Failure("Deceased person record with the provided national number was not found.", statusCode: 404);
        }

        if (person.PersonStatus == PersonStatus.Deceased)
        {
            return ApiResponse<DeathCertificateDto>.Failure("This person is already registered as deceased in the system.", statusCode: 400);
        }

        // 4. Check if Death Certificate already exists for this person
        var hasExistingDeathCert = await _context.DeathCertificates
            .AsNoTracking()
            .AnyAsync(d => d.PersonId == person.Id, cancellationToken);

        if (hasExistingDeathCert)
        {
            return ApiResponse<DeathCertificateDto>.Failure("A death certificate has already been issued for this person.", statusCode: 400);
        }

        // 5. Generate Official Death Certificate Number ("04...") using command IssuingBranchId
        var certificateNumber = await _documentNumberGenerator.GenerateDeathCertificateNumberAsync(command.IssuingBranchId, cancellationToken);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // 6. Create Death Certificate entity
        var deathCertificate = new DeathCertificate
        {
            PersonId = person.Id,
            HospitalBranchId = command.HospitalBranchId,
            IssuingBranchId = command.IssuingBranchId,
            CertificateNumber = certificateNumber,
            DeathDate = command.DeathDate,
            PlaceOfDeath = command.PlaceOfDeath,
            CauseOfDeath = command.CauseOfDeath,
            IssueDate = today,
            QrCodePayload = _qrCodeService.GenerateVerificationToken()
        };

        await _context.DeathCertificates.AddAsync(deathCertificate, cancellationToken);

        // 7. Update Person status to Deceased
        person.PersonStatus = PersonStatus.Deceased;

        // 8. Update active FamilyMember records status to Deceased and set LeftAt date
        var activeFamilyMembers = await _context.FamilyMembers
            .Where(m => m.PersonId == person.Id && m.Status == FamilyMemberStatus.Active)
            .ToListAsync(cancellationToken);

        foreach (var member in activeFamilyMembers)
        {
            member.Status = FamilyMemberStatus.Deceased;
            member.LeftAt = command.DeathDate.ToDateTime(TimeOnly.MinValue);
        }

        // 9. Prepare deactivation of linked employee assignments and revocation of sessions/devices
        var linkedUserId = await _identityService.GetUserIdByPersonIdAsync(person.Id, cancellationToken);
        if (linkedUserId.HasValue && linkedUserId.Value != Guid.Empty)
        {
            await DeactivateDeceasedStaffAndSessionsAsync(linkedUserId.Value, cancellationToken);
        }

        // 10. Save all changes in a single atomic database transaction
        await _context.SaveChangesAsync(cancellationToken);

        // 11. Suspend linked Identity account and remove Admin/redundant SuperAdmin roles
        if (linkedUserId.HasValue && linkedUserId.Value != Guid.Empty)
        {
            await LockDeceasedIdentityAccountAsync(linkedUserId.Value, cancellationToken);
        }

        // 11.1 Trigger Domain Event to notify family members
        var deceasedFullName = $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim();
        var deathEvent = new DeathCertificateIssuedEvent(person.Id, deceasedFullName);
        await _deathCertificateIssuedEventHandler.HandleAsync(deathEvent, cancellationToken);

        // 10. Construct response DTO
        var responseDto = new DeathCertificateDto
        {
            Id = deathCertificate.Id,
            CertificateNumber = deathCertificate.CertificateNumber,
            IssueDate = deathCertificate.IssueDate,
            QrCodePayload = deathCertificate.QrCodePayload,

            PersonId = person.Id,
            NationalNumber = person.NationalNumber,
            FullName = $"{person.FirstName} {person.FatherName} {person.GrandfatherName} {person.FamilyName}".Trim(),
            DateOfBirth = person.DateOfBirth,
            Gender = person.Gender.ToString(),

            DeathDate = deathCertificate.DeathDate,
            PlaceOfDeath = deathCertificate.PlaceOfDeath,
            CauseOfDeath = deathCertificate.CauseOfDeath,

            HospitalBranchId = hospitalBranch.Id,
            HospitalName = hospitalBranch.BranchName,

            IssuingBranchId = branchResult.BranchId,
            IssuingBranchName = branchResult.BranchName,

            CreatedAt = deathCertificate.CreatedAt
        };

        return ApiResponse<DeathCertificateDto>.Success(
            responseDto, message: "Death certificate issued successfully and person status updated to Deceased.", statusCode: 201);
    }

    private async Task DeactivateDeceasedStaffAndSessionsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var activeEmployees = await _context.Employees
            .Where(e => e.UserId == userId && e.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var employee in activeEmployees)
        {
            employee.IsActive = false;
        }

        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked && !rt.IsUsed)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
        }

        var trustedDevices = await _context.UserDevices
            .Where(d => d.UserId == userId && d.IsTrusted)
            .ToListAsync(cancellationToken);

        foreach (var device in trustedDevices)
        {
            device.IsTrusted = false;
        }
    }

    private async Task LockDeceasedIdentityAccountAsync(Guid userId, CancellationToken cancellationToken)
    {
        var userRoles = await _identityService.GetUserRolesAsync(userId, cancellationToken);

        if (userRoles.Contains(AppRoles.Admin))
        {
            await _identityService.RemoveUserRoleAsync(userId, AppRoles.Admin, cancellationToken);
        }

        if (userRoles.Contains(AppRoles.SuperAdmin) &&
            await _identityService.HasOtherActiveSuperAdminAsync(userId, cancellationToken))
        {
            await _identityService.RemoveUserRoleAsync(userId, AppRoles.SuperAdmin, cancellationToken);
        }

        await _identityService.ChangeAccountStatusAsync(userId, AccountStatus.Suspended, cancellationToken);
    }
}
