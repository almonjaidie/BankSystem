using BankSystem.Application.Common;
using BankSystem.Application.Contracts.Kyc;

namespace BankSystem.Application.Abstractions.Kyc;

public interface IKycService
{
    Task<Result<CreateKycSessionResponse>> CreateSessionAsync(Guid userId, CancellationToken ct = default);
    Task<Result<KycStatusResponse>> GetMyStatusAsync(Guid userId, CancellationToken ct = default);
    Task<Result<KycWebhookProcessResult>> ProcessDiditWebhookAsync(string rawBody, string? signatureHeader, CancellationToken ct = default);
}
