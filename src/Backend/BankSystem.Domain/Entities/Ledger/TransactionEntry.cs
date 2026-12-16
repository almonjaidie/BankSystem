using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities.Ledger;

/// <summary>
/// Immutable double-entry ledger row. Never update or delete posted entries.
/// </summary>
public sealed class TransactionEntry : BaseEntity
{
    public Guid TransactionId { get; private set; }
    public Guid LedgerAccountId { get; private set; }
    public EntryDirection Direction { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = "USD";
    public string? Description { get; private set; }

    public Transaction? Transaction { get; private set; }
    public LedgerAccount? LedgerAccount { get; private set; }

    private TransactionEntry() { }

    public TransactionEntry(Guid transactionId, Guid ledgerAccountId, EntryDirection direction, decimal amount, string currency, string? description = null)
    {
        TransactionId = transactionId;
        LedgerAccountId = ledgerAccountId;
        Direction = direction;
        Amount = amount;
        Currency = currency;
        Description = description;
    }
}
