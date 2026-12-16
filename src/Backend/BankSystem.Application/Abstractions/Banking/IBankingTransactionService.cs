using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Transactions;

namespace BankSystem.Application.Abstractions.Banking;

public interface IBankingTransactionService
{
    Task<Result<TransactionReceiptResponse>> DepositAsync(Guid userId, DepositRequest request, CancellationToken ct = default);
    Task<Result<TransactionReceiptResponse>> WithdrawAsync(Guid userId, WithdrawRequest request, CancellationToken ct = default);
    Task<Result<TransactionReceiptResponse>> TransferAsync(Guid userId, TransferRequest request, CancellationToken ct = default);
}
