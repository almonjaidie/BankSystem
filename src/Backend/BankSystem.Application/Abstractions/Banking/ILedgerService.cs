using BankSystem.Application.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Application.Abstractions.Banking;

public sealed record LedgerBalanceDto(decimal AvailableBalance, decimal LedgerBalance, DateTime AsOfUtc);

public interface ILedgerService
{
    Task<Result> ProvisionAccountAsync(Guid bankAccountId, string accountNumber, string currency, AccountStatus status, CancellationToken ct = default);
    Task<Result<LedgerBalanceDto>> GetBalanceAsync(Guid bankAccountId, CancellationToken ct = default);
}
