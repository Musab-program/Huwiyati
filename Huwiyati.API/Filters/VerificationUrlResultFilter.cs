namespace Huwiyati.API.Filters;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Huwiyati.Application.Common;
using Huwiyati.Application.Common.Interfaces;

/// <summary>
/// Result filter that automatically populates <see cref="IVerifiableDocumentDto.VerificationUrl"/>
/// on document responses before JSON serialization.
/// </summary>
public class VerificationUrlResultFilter : IAsyncResultFilter
{
    private readonly IQRCodeService _qrCodeService;

    /// <summary>
    /// Initializes a new instance of the <see cref="VerificationUrlResultFilter"/> class.
    /// </summary>
    /// <param name="qrCodeService">The QR code URL building service.</param>
    public VerificationUrlResultFilter(IQRCodeService qrCodeService)
    {
        _qrCodeService = qrCodeService;
    }

    /// <summary>
    /// Populates <see cref="IVerifiableDocumentDto.VerificationUrl"/> on matching single or collection document responses.
    /// </summary>
    /// <param name="context">The result executing context.</param>
    /// <param name="next">The delegate representing the remainder of result execution.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous filter execution.</returns>
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        if (context.Result is ObjectResult { Value: IApiResponse apiResponse })
        {
            var data = apiResponse.GetData();
            if (data is IVerifiableDocumentDto singleDoc)
            {
                PopulateUrl(singleDoc);
            }
            else if (data is IEnumerable<IVerifiableDocumentDto> docList)
            {
                foreach (var doc in docList)
                {
                    PopulateUrl(doc);
                }
            }
        }

        await next();
    }

    private void PopulateUrl(IVerifiableDocumentDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.QrCodePayload))
        {
            dto.VerificationUrl = _qrCodeService.BuildVerificationUrl(dto.QrCodePayload);
        }
    }
}
