using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities.Ledger;

/// <summary>
/// PostgreSQL mirror of a bank account for ledger posting.
/// Financial source of truth for balance is the sum of posted transaction entries.
/// </summary>
public sealed class LedgerAccount : BaseEntity
{
    public Guid BankAccountId { get; private set; } // same ID as SQL Server BankAccount
    public string AccountNumber { get; private set; } = string.Empty;
    public string Currency { get; private set; } = "USD";
    public AccountStatus Status { get; private set; } = AccountStatus.PendingProvisioning;

    private LedgerAccount() { }

    public LedgerAccount(Guid bankAccountId, string accountNumber, string currency, AccountStatus status)
    {
        BankAccountId = bankAccountId;
        AccountNumber = accountNumber;
        Currency = currency;
        Status = status;
    }
}
