using System.Security.Claims;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Contracts.Accounts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankSystem.Api.Controllers;

[ApiController]
[Route("api/v1/accounts")]
[Authorize]
public sealed class AccountsController(IAccountService accountService) : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await accountService.CreateAsync(userId, request, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await accountService.GetMineAsync(userId, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    [HttpGet("{accountId:guid}/balance")]
    public async Task<IActionResult> GetBalance(Guid accountId, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();
        var result = await accountService.GetBalanceAsync(userId, accountId, ct);
        return result.IsSuccess ? Ok(result.Value) : ProblemFromError(result.Error);
    }

    private bool TryGetUserId(out Guid userId)
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out userId);
    }
}
