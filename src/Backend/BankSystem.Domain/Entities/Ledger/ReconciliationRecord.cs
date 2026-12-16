using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities.Ledger;

public sealed class ReconciliationRecord : BaseEntity
{
    public Guid? LedgerAccountId { get; private set; }
    public string ReconciliationType { get; private set; } = string.Empty;
    public decimal? ExpectedBalance { get; private set; }
    public decimal? ActualBalance { get; private set; }
    public decimal? Difference { get; private set; }
    public string Status { get; private set; } = "Pending"; // Pending/Matched/Mismatch/Resolved
    public string? Notes { get; private set; }

    private ReconciliationRecord() { }
}
