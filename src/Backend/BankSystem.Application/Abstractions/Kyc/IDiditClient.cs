namespace BankSystem.Application.Abstractions.Kyc;

public sealed record DiditSessionResult(string SessionId, string? SessionUrl, string? RawResponseJson);

public interface IDiditClient
{
    Task<DiditSessionResult> CreateSessionAsync(Guid customerId, string customerNumber, CancellationToken ct = default);
}
