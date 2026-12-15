namespace Huwiyati.Application.Organizations.Branches.Queries;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Application.Organizations.Branches.DTOs;

/// <summary>
/// Handles querying active Civil Registry branches designated for citizen account activation.
/// </summary>
public class GetActivationCentersHandler
{
    private readonly IApplicationDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetActivationCentersHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    public GetActivationCentersHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Retrieves all active Civil Registry branches available for physical account activation,
    /// optionally filtered by governorate.
    /// </summary>
    /// <param name="governorate">Optional governorate name filter.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> containing a list of active activation center <see cref="BranchDto"/> items.</returns>
    public async Task<ApiResponse<List<BranchDto>>> HandleAsync(
        string? governorate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.OrganizationBranches
            .AsNoTracking()
            .Where(b => b.IsActive &&
                        b.Organization.IsActive &&
                        b.Organization.Name.Contains("الأحوال المدنية"));

        if (!string.IsNullOrWhiteSpace(governorate))
        {
            var trimmedGovernorate = governorate.Trim();
            query = query.Where(b => b.Governorate == trimmedGovernorate);
        }

        var centers = await query
            .OrderBy(b => b.Governorate)
            .ThenBy(b => b.BranchName)
            .Select(b => new BranchDto
            {
                Id = b.Id,
                OrganizationId = b.OrganizationId,
                OrganizationName = b.Organization.Name,
                BranchName = b.BranchName,
                Governorate = b.Governorate,
                District = b.District,
                AddressDetails = b.AddressDetails,
                PhoneNumber = b.PhoneNumber,
                IsActive = b.IsActive,
                CreatedAt = b.CreatedAt
            })
            .ToListAsync(cancellationToken);

        return ApiResponse<List<BranchDto>>.Success(
            centers,
            message: "Activation centers retrieved successfully.");
    }
}
