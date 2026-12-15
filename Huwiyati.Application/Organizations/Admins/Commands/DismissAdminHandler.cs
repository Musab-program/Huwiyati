namespace Huwiyati.Application.Organizations.Admins.Commands;

using Microsoft.EntityFrameworkCore;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;
using Huwiyati.Domain.Constants;
using Huwiyati.Domain.Events.Organizations;

/// <summary>
/// Handles completely dismissing a branch administrator by revoking both Admin and Employee roles,
/// removing the branch employee assignment, and revoking active refresh tokens.
/// </summary>
public class DismissAdminHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IDomainEventHandler<AdminDismissedEvent> _adminDismissedEventHandler;

    /// <summary>
    /// Initializes a new instance of the <see cref="DismissAdminHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="identityService">The identity management service.</param>
    /// <param name="adminDismissedEventHandler">The event handler for admin dismissal notifications.</param>
    public DismissAdminHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IDomainEventHandler<AdminDismissedEvent> adminDismissedEventHandler)
    {
        _context = context;
        _identityService = identityService;
        _adminDismissedEventHandler = adminDismissedEventHandler;
    }

    /// <summary>
    /// Completely relieves an administrator from both Admin duties and branch employee membership.
    /// </summary>
    /// <param name="employeeId">The employee identifier.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="ApiResponse{T}"/> indicating whether the operation succeeded.</returns>
    public async Task<ApiResponse<bool>> DismissAdminAsync(
        Guid employeeId,
        CancellationToken cancellationToken = default)
    {
        var emp = await _context.Employees
            .FirstOrDefaultAsync(e => e.Id == employeeId, cancellationToken);

        if (emp == null)
        {
            return ApiResponse<bool>.Failure("Admin record was not found.", statusCode: 404);
        }

        var roles = await _identityService.GetUserRolesAsync(emp.UserId, cancellationToken);
        if (!roles.Contains(AppRoles.Admin))
        {
            return ApiResponse<bool>.Failure("The specified employee is not an Admin.", statusCode: 400);
        }

        var branchName = await _context.OrganizationBranches
            .Where(b => b.Id == emp.BranchId)
            .Select(b => b.BranchName)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        // 1. Revoke both Admin and Employee roles (User remains a Citizen only)
        await _identityService.RemoveUserRoleAsync(emp.UserId, AppRoles.Admin, cancellationToken);
        await _identityService.RemoveUserRoleAsync(emp.UserId, AppRoles.Employee, cancellationToken);

        // 2. Revoke all active refresh tokens to prevent session continuation
        var activeTokens = await _context.RefreshTokens
            .Where(rt => rt.UserId == emp.UserId && !rt.IsRevoked && !rt.IsUsed)
            .ToListAsync(cancellationToken);

        foreach (var token in activeTokens)
        {
            token.IsRevoked = true;
        }

        // 3. Remove employee assignment record from the branch (audited automatically via ApplicationDbContext)
        _context.Employees.Remove(emp);
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Notify user
        await _adminDismissedEventHandler.HandleAsync(new AdminDismissedEvent(emp.UserId, branchName), cancellationToken);

        return ApiResponse<bool>.Success(
            true,
            message: "Admin has been completely dismissed from both Admin duties and branch staff.");
    }
}
