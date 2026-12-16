using BankSystem.Domain.Enums;

namespace BankSystem.Application.Contracts.Kyc;

public sealed record CreateKycSessionResponse(Guid VerificationId, string Provider, string? ProviderSessionId, string? SessionUrl, KycStatus Status);
public sealed record KycStatusResponse(Guid? VerificationId, KycStatus Status, string? ReasonCode, DateTime? DecidedAtUtc);
public sealed record KycWebhookProcessResult(bool Accepted, string Message);
