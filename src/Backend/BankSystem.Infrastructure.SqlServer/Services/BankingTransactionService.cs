using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Transactions;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class BankingTransactionService(SqlServerDbContext db, ITransactionPostingService posting) : IBankingTransactionService
{
    public async Task<Result<TransactionReceiptResponse>> DepositAsync(Guid userId, DepositRequest request, CancellationToken ct = default)
    {
        var account = await GetOwnedAccountAsync(userId, request.AccountId, ct);
        if (account.IsFailure) return Result.Failure<TransactionReceiptResponse>(account.Error);

        var a = account.Value!;
        var idempotencyKey = request.IdempotencyKey ?? Guid.NewGuid().ToString("N");
        return await posting.DepositAsync(a.Id, request.Amount, request.Currency, request.Description ?? "Deposit", idempotencyKey, userId, ct);
    }

    public async Task<Result<TransactionReceiptResponse>> WithdrawAsync(Guid userId, WithdrawRequest request, CancellationToken ct = default)
    {
        var account = await GetOwnedAccountAsync(userId, request.AccountId, ct);
        if (account.IsFailure) return Result.Failure<TransactionReceiptResponse>(account.Error);

        var a = account.Value!;
        if (request.Amount > a.PerTransactionLimit)
            return Result.Failure<TransactionReceiptResponse>(Error.Validation("Amount exceeds per-transaction limit."));

        var idempotencyKey = request.IdempotencyKey ?? Guid.NewGuid().ToString("N");
        return await posting.WithdrawAsync(a.Id, request.Amount, request.Currency, request.Description ?? "Withdrawal", idempotencyKey, userId, ct);
    }

    public async Task<Result<TransactionReceiptResponse>> TransferAsync(Guid userId, TransferRequest request, CancellationToken ct = default)
    {
        var source = await GetOwnedAccountAsync(userId, request.SourceAccountId, ct);
        if (source.IsFailure) return Result.Failure<TransactionReceiptResponse>(source.Error);

        var src = source.Value!;
        if (request.Amount > src.PerTransactionLimit)
            return Result.Failure<TransactionReceiptResponse>(Error.Validation("Amount exceeds per-transaction limit."));

        var dest = await db.BankAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.DestinationAccountId, ct);
        if (dest is null) return Result.Failure<TransactionReceiptResponse>(Error.NotFound("Destination account", request.DestinationAccountId.ToString()));
        if (dest.Status != AccountStatus.Active) return Result.Failure<TransactionReceiptResponse>(Error.Conflict("Destination account is not active."));

        var idempotencyKey = request.IdempotencyKey ?? Guid.NewGuid().ToString("N");
        return await posting.TransferAsync(src.Id, dest.Id, request.Amount, request.Currency, request.Description ?? "Transfer", idempotencyKey, userId, ct);
    }

    private async Task<Result<Domain.Entities.BankAccount>> GetOwnedAccountAsync(Guid userId, Guid accountId, CancellationToken ct)
    {
        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null) return Result.Failure<Domain.Entities.BankAccount>(Error.NotFound("Customer", userId.ToString()));

        // Basic compliance gate: require approved KYC for money movement (can be relaxed by policy later).
        if (customer.KycStatus != KycStatus.Approved)
            return Result.Failure<Domain.Entities.BankAccount>(Error.Forbidden("KYC verification must be approved before money movement."));

        var account = await db.BankAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == accountId && x.CustomerId == customer.Id, ct);
        if (account is null) return Result.Failure<Domain.Entities.BankAccount>(Error.NotFound("BankAccount", accountId.ToString()));
        if (account.Status != AccountStatus.Active) return Result.Failure<Domain.Entities.BankAccount>(Error.Conflict("Account is not active."));
        return Result.Success(account);
    }
}
