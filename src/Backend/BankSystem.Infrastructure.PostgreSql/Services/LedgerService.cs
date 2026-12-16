using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Domain.Entities.Ledger;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.PostgreSql.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.PostgreSql.Services;

public sealed class LedgerService(PostgreSqlDbContext db) : ILedgerService
{
    public async Task<Result> ProvisionAccountAsync(Guid bankAccountId, string accountNumber, string currency, AccountStatus status, CancellationToken ct = default)
    {
        var exists = await db.LedgerAccounts.AnyAsync(x => x.BankAccountId == bankAccountId, ct);
        if (exists) return Result.Success();

        db.LedgerAccounts.Add(new LedgerAccount(bankAccountId, accountNumber, currency, status));
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<LedgerBalanceDto>> GetBalanceAsync(Guid bankAccountId, CancellationToken ct = default)
    {
        var account = await db.LedgerAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.BankAccountId == bankAccountId, ct);
        if (account is null)
            return Result.Failure<LedgerBalanceDto>(Error.NotFound("LedgerAccount", bankAccountId.ToString()));

        // Posted ledger entries are the source of truth. Direction: Debit=1, Credit=2.
        var credits = await db.TransactionEntries.AsNoTracking()
            .Where(x => x.LedgerAccountId == account.Id && x.Direction == EntryDirection.Credit)
            .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var debits = await db.TransactionEntries.AsNoTracking()
            .Where(x => x.LedgerAccountId == account.Id && x.Direction == EntryDirection.Debit)
            .SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;

        var balance = credits - debits;
        return Result.Success(new LedgerBalanceDto(balance, balance, DateTime.UtcNow));
    }
}
