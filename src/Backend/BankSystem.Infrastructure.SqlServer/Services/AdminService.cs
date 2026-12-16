using BankSystem.Application.Abstractions;
using BankSystem.Application.Abstractions.Banking;
using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Admin;
using BankSystem.Domain.Entities;
using BankSystem.Domain.Enums;
using BankSystem.Infrastructure.SqlServer.Data;
using Microsoft.EntityFrameworkCore;

namespace BankSystem.Infrastructure.SqlServer.Services;

public sealed class AdminService(SqlServerDbContext db, IFinancialStatsService stats, IDateTimeProvider clock) : IAdminService
{
    public async Task<Result<AdminDashboardResponse>> GetDashboardAsync(CancellationToken ct = default)
    {
        var customers = await db.Customers.CountAsync(ct);
        var accounts = await db.BankAccounts.CountAsync(ct);
        var pendingKyc = await db.KycVerifications.CountAsync(x => x.Status == KycStatus.InReview || x.Status == KycStatus.ManualReviewRequired || x.Status == KycStatus.PendingSession, ct);
        var txCount = await stats.GetTransactionCountAsync(ct);
        return Result.Success(new AdminDashboardResponse(customers, accounts, pendingKyc, txCount));
    }

    public async Task<Result<IReadOnlyList<AdminCustomerResponse>>> GetCustomersAsync(CancellationToken ct = default)
    {
        var items = await db.Customers.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(200)
            .Select(x => new AdminCustomerResponse(x.Id, x.CustomerNumber, x.FirstName, x.LastName, x.KycStatus, x.IsActive))
            .ToListAsync(ct);
        return Result.Success<IReadOnlyList<AdminCustomerResponse>>(items);
    }

    public async Task<Result<IReadOnlyList<AdminKycResponse>>> GetPendingKycAsync(CancellationToken ct = default)
    {
        var items = await db.KycVerifications.AsNoTracking()
            .Where(x => x.Status == KycStatus.InReview || x.Status == KycStatus.ManualReviewRequired || x.Status == KycStatus.PendingSession)
            .OrderByDescending(x => x.CreatedAtUtc).Take(200)
            .Select(x => new AdminKycResponse(x.Id, x.CustomerId, x.Status, x.ProviderSessionId, x.CreatedAtUtc))
            .ToListAsync(ct);
        return Result.Success<IReadOnlyList<AdminKycResponse>>(items);
    }

    public async Task<Result> ReviewKycAsync(Guid verificationId, AdminKycReviewRequest request, CancellationToken ct = default)
    {
        var verification = await db.KycVerifications.Include(x => x.Customer).FirstOrDefaultAsync(x => x.Id == verificationId, ct);
        if (verification is null) return Result.Failure(Error.NotFound("KycVerification", verificationId.ToString()));

        typeof(KycVerification).GetProperty(nameof(KycVerification.Status))!.SetMethod!.Invoke(verification, [request.Status]);
        typeof(KycVerification).GetProperty(nameof(KycVerification.ReasonCode))!.SetMethod!.Invoke(verification, [request.ReasonCode]);
        typeof(KycVerification).GetProperty(nameof(KycVerification.DecidedAtUtc))!.SetMethod!.Invoke(verification, [clock.UtcNow]);
        if (verification.Customer is not null)
            verification.Customer.GetType().GetProperty(nameof(Customer.KycStatus))!.SetMethod!.Invoke(verification.Customer, [request.Status]);

        db.AuditLogs.Add(new AuditLog("kyc.reviewed", "KycVerification", verification.Id.ToString(), null, null,
            $"{{\"status\":\"{request.Status}\",\"reason\":\"{request.ReasonCode}\"}}"));
        db.OutboxMessages.Add(new OutboxMessage("kyc.status-changed", "KycVerification", verification.Id.ToString(),
            $"{{\"verificationId\":\"{verification.Id}\",\"customerId\":\"{verification.CustomerId}\",\"status\":\"{request.Status}\"}}"));

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<AdminAuditLogResponse>>> GetAuditLogsAsync(CancellationToken ct = default)
    {
        var items = await db.AuditLogs.AsNoTracking().OrderByDescending(x => x.CreatedAtUtc).Take(200)
            .Select(x => new AdminAuditLogResponse(x.Id, x.Action, x.EntityType, x.EntityId, x.CreatedAtUtc))
            .ToListAsync(ct);
        return Result.Success<IReadOnlyList<AdminAuditLogResponse>>(items);
    }
}
