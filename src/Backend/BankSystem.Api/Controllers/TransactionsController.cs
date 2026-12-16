using System.Security.Claims;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Contracts.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/v1/transactions")]
[Authorize]
public sealed class TransactionsController(IBankingTransactionService transactions) : ApiControllerBase
{
    [HttpPost("deposits")]
    public async Task<IActionResult> Deposit([FromBody] DepositRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await transactions.DepositAsync(userId, request with { IdempotencyKey = ResolveIdempotencyKey(request.IdempotencyKey) }, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpPost("withdrawals")]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await transactions.WithdrawAsync(userId, request with { IdempotencyKey = ResolveIdempotencyKey(request.IdempotencyKey) }, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpPost("transfers")]
    public async Task<IActionResult> Transfer([FromBody] TransferRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await transactions.TransferAsync(userId, request with { IdempotencyKey = ResolveIdempotencyKey(request.IdempotencyKey) }, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    private string? ResolveIdempotencyKey(string? fromBody)
    {
        if (!string.IsNullOrWhiteSpace(fromBody)) return fromBody;
        if (Request.Headers.TryGetValue("Idempotency-Key", out var h) && !string.IsNullOrWhiteSpace(h)) return h.ToString();
        return null;
    }

    private bool TryGetUserId(out Guid userId)
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out userId);
    }
}
