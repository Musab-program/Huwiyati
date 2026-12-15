namespace Huwiyati.Domain.Events.Authentication;

using Huwiyati.Domain.Common;

/// <summary>
/// Domain event raised when an administrative suspension is lifted from a citizen account.
/// </summary>
public class AccountUnsuspendedEvent : BaseEvent
{
    /// <summary>
    /// Gets the unique identifier of the unsuspended user account.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the registered email address of the user.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountUnsuspendedEvent"/> class.
    /// </summary>
    /// <param name="userId">The unique user identifier.</param>
    /// <param name="email">The user's registered email address.</param>
    public AccountUnsuspendedEvent(Guid userId, string email)
    {
        UserId = userId;
        Email = email;
    }
}
