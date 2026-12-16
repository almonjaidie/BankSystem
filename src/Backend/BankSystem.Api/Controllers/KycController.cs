using System.Security.Claims;
using BankSystem.Application.Abstractions.Kyc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/v1/kyc")]
[Authorize]
public sealed class KycController(IKycService kycService) : ApiControllerBase
{
    [HttpPost("sessions")]
    public async Task<IActionResult> CreateSession(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await kycService.CreateSessionAsync(userId, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpGet("status")]
    public async Task<IActionResult> Status(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await kycService.GetMyStatusAsync(userId, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out userId);
    }
}
