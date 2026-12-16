using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Accounts;

namespace BankSystem.Application.Abstractions.Banking;

public interface IAccountService
{
    Task<Result<AccountResponse>> CreateAsync(Guid userId, CreateAccountRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AccountResponse>>> GetMineAsync(Guid userId, CancellationToken ct = default);
    Task<Result<AccountBalanceResponse>> GetBalanceAsync(Guid userId, Guid accountId, CancellationToken ct = default);
}
