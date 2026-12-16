using BankSystem.Domain.Enums;

namespace BankSystem.Application.Contracts.Transactions;

public sealed record DepositRequest(Guid AccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);
public sealed record WithdrawRequest(Guid AccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);
public sealed record TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount, string Currency = "USD", string? Description = null, string? IdempotencyKey = null);

public sealed record TransactionReceiptResponse(
    Guid TransactionId,
    string ExternalReference,
    TransactionType Type,
    TransactionStatus Status,
    decimal Amount,
    string Currency,
    Guid? SourceAccountId,
    Guid? DestinationAccountId,
    DateTime CreatedAtUtc,
    DateTime? PostedAtUtc,
    string? Description);
