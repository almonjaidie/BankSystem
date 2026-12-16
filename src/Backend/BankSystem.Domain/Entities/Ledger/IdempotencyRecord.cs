using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities.Ledger;

public sealed class IdempotencyRecord : BaseEntity
{
    public string Scope { get; private set; } = string.Empty; // e.g. "transfer", "deposit"
    public string IdempotencyKey { get; private set; } = string.Empty;
    public string RequestHash { get; private set; } = string.Empty;
    public string? ResponseSnapshotJson { get; private set; }
    public string Status { get; private set; } = "Processing"; // Processing/Completed/Failed
    public Guid? TransactionId { get; private set; }
    public DateTime ExpiresAtUtc { get; private set; }

    private IdempotencyRecord() { }

    public IdempotencyRecord(string scope, string idempotencyKey, string requestHash, DateTime expiresAtUtc)
    {
        Scope = scope;
        IdempotencyKey = idempotencyKey;
        RequestHash = requestHash;
        ExpiresAtUtc = expiresAtUtc;
    }

    public void MarkCompleted(Guid transactionId, string? responseSnapshotJson)
    {
        Status = "Completed";
        TransactionId = transactionId;
        ResponseSnapshotJson = responseSnapshotJson;
    }
}
