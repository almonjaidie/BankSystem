using BankSystem.Domain.Enums;

namespace BankSystem.Application.Contracts.Admin;

public sealed record AdminDashboardResponse(int TotalCustomers, int TotalAccounts, int PendingKyc, int TotalTransactions);
public sealed record AdminCustomerResponse(Guid CustomerId, string CustomerNumber, string FirstName, string LastName, KycStatus KycStatus, bool IsActive);
public sealed record AdminKycReviewRequest(KycStatus Status, string? ReasonCode);
public sealed record AdminKycResponse(Guid VerificationId, Guid CustomerId, KycStatus Status, string? ProviderSessionId, DateTime CreatedAtUtc);
public sealed record AdminAuditLogResponse(Guid Id, string Action, string EntityType, string? EntityId, DateTime CreatedAtUtc);
