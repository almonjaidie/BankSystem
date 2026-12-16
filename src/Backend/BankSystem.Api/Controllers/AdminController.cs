using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Contracts.Admin;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/v1/admin")]
[Authorize(Policy = "AdminOnly")]
public sealed class AdminController(IAdminService admin) : ApiControllerBase
{
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard(CancellationToken ct)
    {
        var result = await admin.GetDashboardAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpGet("customers")]
    public async Task<IActionResult> Customers(CancellationToken ct)
    {
        var result = await admin.GetCustomersAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpGet("kyc/pending")]
    public async Task<IActionResult> PendingKyc(CancellationToken ct)
    {
        var result = await admin.GetPendingKycAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpPost("kyc/{verificationId:guid}/review")]
    public async Task<IActionResult> ReviewKyc(Guid verificationId, [FromBody] AdminKycReviewRequest request, CancellationToken ct)
    {
        var result = await admin.ReviewKycAsync(verificationId, request, ct);
        return result.IsSuccess ? NoContent() : ProblemFromError(result.Error);
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> AuditLogs(CancellationToken ct)
    {
        var result = await admin.GetAuditLogsAsync(ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }
}
