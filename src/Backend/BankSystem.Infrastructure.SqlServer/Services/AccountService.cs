using System.Security.Cryptography;
using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Accounts;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class AccountService(SqlServerDbContext db, ILedgerService ledgerService, IDateTimeProvider clock) : IAccountService
{
    public async Task<Result<AccountResponse>> CreateAsync(Guid userId, CreateAccountRequest request, CancellationToken ct = default)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null)
            return Result.Failure<AccountResponse>(Error.NotFound("Customer", userId.ToString()));

        if (!customer.IsActive)
            return Result.Failure<AccountResponse>(Error.Forbidden("Customer is not active."));

        var currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant();
        if (currency.Length != 3)
            return Result.Failure<AccountResponse>(Error.Validation("Currency must be a 3-letter code."));

        var account = new BankAccount(customer.Id, GenerateAccountNumber(), request.AccountType, currency, 5000m, 1000m);
        db.BankAccounts.Add(account);
        db.OutboxMessages.Add(new OutboxMessage("bank-account.created", "BankAccount", account.Id.ToString(),
            $"{{\"bankAccountId\":\"{account.Id}\",\"accountNumber\":\"{account.AccountNumber}\",\"currency\":\"{currency}\"}}"));
        await db.SaveChangesAsync(ct);

        // Best-effort ledger provisioning (PG is source of truth for balances). Outbox remains for retry/reconciliation.
        var provision = await ledgerService.ProvisionAccountAsync(account.Id, account.AccountNumber, currency, AccountStatus.Active, ct);
        if (provision.IsSuccess)
        {
            typeof(BankAccount).GetProperty(nameof(BankAccount.Status))!.SetMethod!.Invoke(account, [AccountStatus.Active]);
            typeof(BankAccount).GetProperty(nameof(BankAccount.LedgerProvisionedAtUtc))!.SetMethod!.Invoke(account, [clock.UtcNow]);
            await db.SaveChangesAsync(ct);
        }

        return Result.Success(await MapAsync(account, ct));
    }

    public async Task<Result<IReadOnlyList<AccountResponse>>> GetMineAsync(Guid userId, CancellationToken ct = default)
    {
        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null) return Result.Success<IReadOnlyList<AccountResponse>>([]);

        var accounts = await db.BankAccounts.AsNoTracking().Where(x => x.CustomerId == customer.Id).OrderByDescending(x => x.CreatedAtUtc).ToListAsync(ct);
        var list = new List<AccountResponse>(accounts.Count);
        foreach (var a in accounts)
            list.Add(await MapAsync(a, ct));
        return Result.Success<IReadOnlyList<AccountResponse>>(list);
    }

    public async Task<Result<AccountBalanceResponse>> GetBalanceAsync(Guid userId, Guid accountId, CancellationToken ct = default)
    {
        var customer = await db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, ct);
        if (customer is null) return Result.Failure<AccountBalanceResponse>(Error.NotFound("Customer", userId.ToString()));

        var account = await db.BankAccounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == accountId && x.CustomerId == customer.Id, ct);
        if (account is null) return Result.Failure<AccountBalanceResponse>(Error.NotFound("BankAccount", accountId.ToString()));

        var balance = await ledgerService.GetBalanceAsync(account.Id, ct);
        if (balance.IsFailure)
            return Result.Success(new AccountBalanceResponse(account.Id, account.AccountNumber, 0m, 0m, account.Currency, clock.UtcNow, "Unavailable-LedgerNotProvisioned"));

        return Result.Success(new AccountBalanceResponse(account.Id, account.AccountNumber, balance.Value!.AvailableBalance, balance.Value.LedgerBalance, account.Currency, balance.Value.AsOfUtc, "PostgreSQL-Ledger"));
    }

    private async Task<AccountResponse> MapAsync(BankAccount account, CancellationToken ct)
    {
        var balance = await ledgerService.GetBalanceAsync(account.Id, ct);
        return new AccountResponse(
            account.Id,
            account.AccountNumber,
            account.AccountType,
            account.Currency,
            account.Status,
            balance.IsSuccess ? balance.Value!.AvailableBalance : 0m,
            balance.IsSuccess ? balance.Value!.LedgerBalance : 0m,
            balance.IsSuccess ? balance.Value!.AsOfUtc : null);
    }

    private static string GenerateAccountNumber()
    {
        // 12-digit numeric account number (simple baseline; uniqueness enforced by DB index).
        var n = RandomNumberGenerator.GetInt32(10000000, 99999999);
        var m = RandomNumberGenerator.GetInt32(1000, 9999);
        return $"10{DateTime.UtcNow:yyMMdd}{n % 10000:D4}{m}";
    }
}
