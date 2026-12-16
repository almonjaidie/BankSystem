using BankSystem.Application.Abstractions.Kyc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/v1/webhooks/didit")]
public sealed class DiditWebhookController(IKycService kycService) : ApiControllerBase
{
    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Receive(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var rawBody = await reader.ReadToEndAsync(ct);

        // Header name should match Didit documentation/configuration.
        var signature = Request.Headers["X-Signature"].FirstOrDefault()
            ?? Request.Headers["X-Didit-Signature"].FirstOrDefault()
            ?? Request.Headers["X-Webhook-Signature"].FirstOrDefault();

        var result = await kycService.ProcessDiditWebhookAsync(rawBody, signature, ct);
        if (result.IsSuccess) return Ok(result.Value);

        // Return 401/400 as appropriate; 200 only for accepted/duplicate processing.
        return ProblemFromError(result.Error);
    }
}
