using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities.Ledger;

public sealed class FinancialOutboxMessage : BaseEntity
{
    public string EventType { get; private set; } = string.Empty;
    public string AggregateType { get; private set; } = string.Empty;
    public string AggregateId { get; private set; } = string.Empty;
    public string PayloadJson { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? DispatchedAtUtc { get; private set; }
    public int AttemptCount { get; private set; }
    public string? LastError { get; private set; }
    public string Status { get; private set; } = "Pending";

    private FinancialOutboxMessage() { }

    public FinancialOutboxMessage(string eventType, string aggregateType, string aggregateId, string payloadJson, DateTime occurredAtUtc)
    {
        EventType = eventType;
        AggregateType = aggregateType;
        AggregateId = aggregateId;
        PayloadJson = payloadJson;
        OccurredAtUtc = occurredAtUtc;
    }
}
