namespace Huwiyati.Domain.Events.Authentication;

using Huwiyati.Domain.Common;

/// <summary>
/// Domain event raised when a citizen account is administratively suspended.
/// </summary>
public class AccountSuspendedEvent : BaseEvent
{
    /// <summary>
    /// Gets the unique identifier of the suspended user account.
    /// </summary>
    public Guid UserId { get; }

    /// <summary>
    /// Gets the registered email address of the suspended user.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Gets the administrative reason documented for the suspension.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AccountSuspendedEvent"/> class.
    /// </summary>
    /// <param name="userId">The unique user identifier.</param>
    /// <param name="email">The user's registered email address.</param>
    /// <param name="reason">The reason for administrative suspension.</param>
    public AccountSuspendedEvent(Guid userId, string email, string reason)
    {
        UserId = userId;
        Email = email;
        Reason = reason;
    }
}
