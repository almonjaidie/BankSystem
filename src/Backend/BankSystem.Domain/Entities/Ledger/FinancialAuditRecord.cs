using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities.Ledger;

public sealed class FinancialAuditRecord : BaseEntity
{
    public Guid? TransactionId { get; private set; }
    public Guid? ActorUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string? CorrelationId { get; private set; }
    public string? MetadataJson { get; private set; }

    private FinancialAuditRecord() { }
}
