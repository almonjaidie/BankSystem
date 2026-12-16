using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities.Ledger;

public sealed class Transaction : BaseEntity
{
    public string ExternalReference { get; private set; } = string.Empty;
    public TransactionType Type { get; private set; }
    public TransactionStatus Status { get; private set; } = TransactionStatus.Pending;
    public Guid? SourceLedgerAccountId { get; private set; }
    public Guid? DestinationLedgerAccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public string? Description { get; private set; }
    public string? IdempotencyKey { get; private set; }
    public Guid? RequestedByUserId { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }
    public string? FailureReason { get; private set; }
    public Guid? ReversalOfTransactionId { get; private set; }

    public ICollection<TransactionEntry> Entries { get; private set; } = new List<TransactionEntry>();

    private Transaction() { }

    public Transaction(string externalReference, TransactionType type, decimal amount, string currency, string? description, string? idempotencyKey, Guid? requestedByUserId,
        Guid? sourceLedgerAccountId, Guid? destinationLedgerAccountId)
    {
        ExternalReference = externalReference;
        Type = type;
        Amount = amount;
        Currency = currency;
        Description = description;
        IdempotencyKey = idempotencyKey;
        RequestedByUserId = requestedByUserId;
        SourceLedgerAccountId = sourceLedgerAccountId;
        DestinationLedgerAccountId = destinationLedgerAccountId;
    }

    public void MarkCompleted(DateTime utcNow)
    {
        Status = TransactionStatus.Completed;
        PostedAtUtc = utcNow;
        MarkUpdated(utcNow);
    }

    public void MarkFailed(string reason, DateTime utcNow)
    {
        Status = TransactionStatus.Failed;
        FailureReason = reason;
        MarkUpdated(utcNow);
    }
}
