namespace Huwiyati.Application.Authentication.Commands;

/// <summary>
/// Command to administratively suspend a citizen user account with a documented reason.
/// </summary>
public class SuspendCitizenAccountCommand
{
    /// <summary>
    /// Gets or sets the national identification number of the citizen account to suspend.
    /// </summary>
    public string NationalNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the administrative reason documented for suspending the account.
    /// </summary>
    public string Reason { get; set; } = string.Empty;
}
