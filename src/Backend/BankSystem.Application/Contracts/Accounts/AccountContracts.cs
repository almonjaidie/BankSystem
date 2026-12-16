using BankSystem.Domain.Enums;

namespace BankSystem.Application.Contracts.Accounts;

public sealed record CreateAccountRequest(AccountType AccountType, string Currency = "USD");
public sealed record AccountResponse(Guid AccountId, string AccountNumber, AccountType AccountType, string Currency, AccountStatus Status, decimal AvailableBalance, decimal LedgerBalance, DateTime? BalanceAsOfUtc);
public sealed record AccountBalanceResponse(Guid AccountId, string AccountNumber, decimal AvailableBalance, decimal LedgerBalance, string Currency, DateTime AsOfUtc, string Source);
