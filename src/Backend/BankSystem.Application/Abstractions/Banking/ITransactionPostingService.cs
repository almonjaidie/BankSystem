using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Transactions;

namespace BankSystem.Application.Abstractions.Banking;

public interface ITransactionPostingService
{
    Task<Result<TransactionReceiptResponse>> DepositAsync(Guid bankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default);
    Task<Result<TransactionReceiptResponse>> WithdrawAsync(Guid bankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default);
    Task<Result<TransactionReceiptResponse>> TransferAsync(Guid sourceBankAccountId, Guid destinationBankAccountId, decimal amount, string currency, string description, string idempotencyKey, Guid requestedByUserId, CancellationToken ct = default);
}
