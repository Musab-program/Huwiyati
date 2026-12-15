namespace Huwiyati.Application.Authentication.Commands;

/// <summary>
/// Command to lift an administrative suspension from a citizen user account.
/// </summary>
public class UnsuspendCitizenAccountCommand
{
    /// <summary>
    /// Gets or sets the national identification number of the citizen account to unsuspend.
    /// </summary>
    public string NationalNumber { get; set; } = string.Empty;
}
