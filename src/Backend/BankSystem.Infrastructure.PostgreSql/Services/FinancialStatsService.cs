using BankSystem.Application.Abstractions.Banking;
using BankSystem.Infrastructure.PostgreSql.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.PostgreSql.Services;

public sealed class FinancialStatsService(PostgreSqlDbContext db) : IFinancialStatsService
{
    public Task<int> GetTransactionCountAsync(CancellationToken ct = default) => db.Transactions.CountAsync(ct);
}
