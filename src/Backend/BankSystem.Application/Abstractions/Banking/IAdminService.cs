using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Admin;

namespace BankSystem.Application.Abstractions.Banking;

public interface IAdminService
{
    Task<Result<AdminDashboardResponse>> GetDashboardAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AdminCustomerResponse>>> GetCustomersAsync(CancellationToken ct = default);
    Task<Result<IReadOnlyList<AdminKycResponse>>> GetPendingKycAsync(CancellationToken ct = default);
    Task<Result> ReviewKycAsync(Guid verificationId, AdminKycReviewRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AdminAuditLogResponse>>> GetAuditLogsAsync(CancellationToken ct = default);
}
