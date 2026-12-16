namespace BankSystem.Application.Abstractions.Banking;

public interface IFinancialStatsService
{
    Task<int> GetTransactionCountAsync(CancellationToken ct = default);
}
