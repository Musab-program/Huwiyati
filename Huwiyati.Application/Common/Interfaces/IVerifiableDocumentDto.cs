namespace Huwiyati.Application.Common.Interfaces;

/// <summary>
/// Marker contract for document DTOs that expose a QR verification payload and public verification URL.
/// </summary>
public interface IVerifiableDocumentDto
{
    /// <summary>
    /// Gets the raw verification token or QR code payload.
    /// </summary>
    string? QrCodePayload { get; }

    /// <summary>
    /// Gets or sets the full web verification URL constructed from <see cref="QrCodePayload"/>.
    /// </summary>
    string? VerificationUrl { get; set; }
}
