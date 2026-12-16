using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Transactions;
using BankSystem.Domain.Entities.Ledger;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.PostgreSql.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.PostgreSql.Services;

public sealed class LedgerTransactionPostingService(PostgreSqlDbContext db, IDateTimeProvider clock) : ITransactionPostingService
{
    private static readonly Guid SystemAccountId = Guid.Parse("00000000-0000-0000-0000-000000000001");

    public Task<Result<TransactionReceiptResponse>> DepositAsync(Guid bankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default)
        => PostAsync(TransactionType.Deposit, bankAccountId, null, amount, currency, description, idempotencyKey, requestedByUserId, ct);

    public Task<Result<TransactionReceiptResponse>> WithdrawAsync(Guid bankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default)
        => PostAsync(TransactionType.Withdrawal, bankAccountId, null, amount, currency, description, idempotencyKey, requestedByUserId, ct);

    public Task<Result<TransactionReceiptResponse>> TransferAsync(Guid sourceBankAccountId, Guid destinationBankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default)
        => PostAsync(TransactionType.Transfer, sourceBankAccountId, destinationBankAccountId, amount, currency, description, idempotencyKey, requestedByUserId, ct);

    private async Task<Result<TransactionReceiptResponse>> PostAsync(TransactionType type, Guid sourceBankAccountId, Guid? destinationBankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct)
    {
        if (amount <= 0) return Result.Failure<TransactionReceiptResponse>(Error.Validation("Amount must be greater than zero."));
        currency = (currency ?? "USD").Trim().ToUpperInvariant();
        if (currency.Length != 3) return Result.Failure<TransactionReceiptResponse>(Error.Validation("Currency must be a 3-letter code."));
        if (string.IsNullOrWhiteSpace(idempotencyKey)) return Result.Failure<TransactionReceiptResponse>(Error.Validation("Idempotency key is required."));
        if (type == TransactionType.Transfer && (destinationBankAccountId is null || destinationBankAccountId == Guid.Empty))
            return Result.Failure<TransactionReceiptResponse>(Error.Validation("Destination account is required."));
        if (type == TransactionType.Transfer && destinationBankAccountId == sourceBankAccountId)
            return Result.Failure<TransactionReceiptResponse>(Error.Validation("Source and destination accounts must be different."));

        var scope = type.ToString().ToLowerInvariant();
        var requestHash = Hash($"{scope}|{sourceBankAccountId}|{destinationBankAccountId}|{amount.ToString("0.0000", CultureInfo.InvariantCulture)}|{currency}|{requestedByUserId}");

        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable, ct);
        try
        {
            var existing = await db.IdempotencyRecords.FirstOrDefaultAsync(x => x.Scope == scope && x.IdempotencyKey == idempotencyKey, ct);
            if (existing is not null)
            {
                if (existing.RequestHash != requestHash)
                    return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Idempotency key was already used for a different request."));
                if (existing.TransactionId is Guid existingTxId)
                {
                    var existingTx = await db.Transactions.AsNoTracking().FirstOrDefaultAsync(x => x.Id == existingTxId, ct);
                    if (existingTx is not null)
                    {
                        await tx.CommitAsync(ct); // nothing written
                        return Result.Success(ToReceipt(existingTx));
                    }
                }
                return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Transaction is already processing."));
            }

            await EnsureSystemAccountAsync(currency, ct);

            // Deterministic lock order to avoid deadlocks.
            var ids = type == TransactionType.Transfer
                ? new[] { sourceBankAccountId, destinationBankAccountId!.Value }.OrderBy(x => x).ToArray()
                : new[] { sourceBankAccountId };

            var locked = new Dictionary<Guid, LedgerAccount>();
            foreach (var id in ids)
            {
                var acct = await db.LedgerAccounts
                    .FromSql($"SELECT * FROM ledger_accounts WHERE \"BankAccountId\" = {id} FOR UPDATE")
                    .FirstOrDefaultAsync(ct);
                if (acct is null) { await tx.RollbackAsync(ct); return Result.Failure<TransactionReceiptResponse>(Error.NotFound("LedgerAccount", id.ToString())); }
                if (acct.Currency != currency) { await tx.RollbackAsync(ct); return Result.Failure<TransactionReceiptResponse>(Error.Validation("Account currency mismatch.")); }
                if (acct.Status != AccountStatus.Active) { await tx.RollbackAsync(ct); return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Account is not active for transactions.")); }
                locked[id] = acct;
            }

            var source = locked[sourceBankAccountId];
            LedgerAccount? destination = type == TransactionType.Transfer ? locked[destinationBankAccountId!.Value] : null;
            var system = await db.LedgerAccounts
                .FromSql($"SELECT * FROM ledger_accounts WHERE \"BankAccountId\" = {SystemAccountId} FOR UPDATE")
                .FirstOrDefaultAsync(ct);
            if (system is null) { await tx.RollbackAsync(ct); return Result.Failure<TransactionReceiptResponse>(Error.Unexpected("System ledger account is not available.")); }

            if (type is TransactionType.Withdrawal or TransactionType.Transfer)
            {
                var balance = await GetBalanceAsync(source.Id, ct);
                if (balance < amount) { await tx.RollbackAsync(ct); return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Insufficient funds.")); }
            }

            var now = clock.UtcNow;
            var trx = new Transaction(GenerateReference(), type, amount, currency, description, idempotencyKey, requestedByUserId,
                sourceBankAccountId, type == TransactionType.Transfer ? destinationBankAccountId : SystemAccountId);
            trx.MarkCompleted(now);
            db.Transactions.Add(trx);

            switch (type)
            {
                case TransactionType.Deposit:
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, system.Id, EntryDirection.Debit, amount, currency, "Deposit funding source"));
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, source.Id, EntryDirection.Credit, amount, currency, description));
                    break;
                case TransactionType.Withdrawal:
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, source.Id, EntryDirection.Debit, amount, currency, description));
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, system.Id, EntryDirection.Credit, amount, currency, "Withdrawal settlement"));
                    break;
                case TransactionType.Transfer:
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, source.Id, EntryDirection.Debit, amount, currency, description));
                    db.TransactionEntries.Add(new TransactionEntry(trx.Id, destination!.Id, EntryDirection.Credit, amount, currency, description));
                    break;
            }

            var idem = new IdempotencyRecord(scope, idempotencyKey, requestHash, now.AddDays(7));
            var receipt = ToReceipt(trx);
            idem.MarkCompleted(trx.Id, JsonSerializer.Serialize(receipt));
            db.IdempotencyRecords.Add(idem);

            db.FinancialOutboxMessages.Add(new FinancialOutboxMessage("transaction.posted", "Transaction", trx.Id.ToString(), JsonSerializer.Serialize(receipt), now));

            await db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return Result.Success(receipt);
        }
        catch (DbUpdateException ex)
        {
            await tx.RollbackAsync(ct);
            return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Transaction conflict (possible duplicate or concurrency issue): " + ex.GetBaseException().Message));
        }
    }

    private async Task EnsureSystemAccountAsync(string currency, CancellationToken ct)
    {
        if (await db.LedgerAccounts.AnyAsync(x => x.Id == SystemAccountId, ct)) return;
        db.LedgerAccounts.Add(new LedgerAccount(SystemAccountId, "SYS-CLEARING-0001", currency, AccountStatus.Active));
        await db.SaveChangesAsync(ct);
    }

    private async Task<decimal> GetBalanceAsync(Guid ledgerAccountId, CancellationToken ct)
    {
        var credits = await db.TransactionEntries.Where(x => x.LedgerAccountId == ledgerAccountId && x.Direction == EntryDirection.Credit).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        var debits = await db.TransactionEntries.Where(x => x.LedgerAccountId == ledgerAccountId && x.Direction == EntryDirection.Debit).SumAsync(x => (decimal?)x.Amount, ct) ?? 0m;
        return credits - debits;
    }

    private static TransactionReceiptResponse ToReceipt(Transaction tx) => new(tx.Id, tx.ExternalReference, tx.Type, tx.Status, tx.Amount, tx.Currency, tx.SourceLedgerAccountId, tx.DestinationLedgerAccountId, tx.CreatedAtUtc, tx.PostedAtUtc, tx.Description);
    private static string GenerateReference() => $"TXN-{DateTime.UtcNow:yyyyMMddHHmmssfff}-{RandomNumberGenerator.GetInt32(100000, 999999)}";
    private static string Hash(string value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
