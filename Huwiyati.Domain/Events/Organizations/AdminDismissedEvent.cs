namespace Huwiyati.Domain.Events.Organizations;

using Huwiyati.Domain.Common;

/// <summary>
/// Domain event raised when a branch administrator is completely dismissed from both admin and branch employee duties.
/// </summary>
public class AdminDismissedEvent : BaseEvent
{
    /// <summary>
    /// Gets or sets the unique identifier of the dismissed administrator user.
    /// </summary>
    public Guid UserId { get; set; }

    /// <summary>
    /// Gets or sets the name of the branch from which the administrator was dismissed.
    /// </summary>
    public string BranchName { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdminDismissedEvent"/> class.
    /// </summary>
    /// <param name="userId">The unique identifier of the dismissed administrator user.</param>
    /// <param name="branchName">The name of the branch.</param>
    public AdminDismissedEvent(Guid userId, string branchName)
    {
        UserId = userId;
        BranchName = branchName;
    }
}
