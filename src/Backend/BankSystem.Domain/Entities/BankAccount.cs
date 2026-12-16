using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities;

public sealed class BankAccount : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public string AccountNumber { get; private set; } = string.Empty;
    public AccountType AccountType { get; private set; }
    public string Currency { get; private set; } = "USD";
    public AccountStatus Status { get; private set; } = AccountStatus.PendingProvisioning;
    public decimal DailyTransferLimit { get; private set; }
    public decimal PerTransactionLimit { get; private set; }
    public DateTime? LedgerProvisionedAtUtc { get; private set; }
    public DateTime? ClosedAtUtc { get; private set; }

    public Customer? Customer { get; private set; }
    public AccountBalanceSnapshot? BalanceSnapshot { get; private set; }

    private BankAccount() { }

    public BankAccount(Guid customerId, string accountNumber, AccountType accountType, string currency, decimal dailyTransferLimit, decimal perTransactionLimit)
    {
        CustomerId = customerId;
        AccountNumber = accountNumber;
        AccountType = accountType;
        Currency = currency;
        DailyTransferLimit = dailyTransferLimit;
        PerTransactionLimit = perTransactionLimit;
    }
}
