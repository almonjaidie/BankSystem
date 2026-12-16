using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

/// <summary>
/// Non-authoritative balance projection for display/read optimization.
/// PostgreSQL ledger is the financial source of truth.
/// </summary>
public sealed class AccountBalanceSnapshot : BaseEntity
{
    public Guid BankAccountId { get; private set; }
    public decimal AvailableBalance { get; private set; }
    public decimal LedgerBalance { get; private set; }
    public DateTime AsOfUtc { get; private set; }
    public string? SourceEventId { get; private set; }

    public BankAccount? BankAccount { get; private set; }

    private AccountBalanceSnapshot() { }

    public AccountBalanceSnapshot(Guid bankAccountId, decimal availableBalance, decimal ledgerBalance, DateTime asOfUtc, string? sourceEventId = null)
    {
        BankAccountId = bankAccountId;
        AvailableBalance = availableBalance;
        LedgerBalance = ledgerBalance;
        AsOfUtc = asOfUtc;
        SourceEventId = sourceEventId;
    }
}
