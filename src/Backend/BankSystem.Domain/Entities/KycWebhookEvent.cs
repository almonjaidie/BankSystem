using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class KycWebhookEvent : BaseEntity
{
    public string Provider { get; private set; } = "Didit";
    public string ProviderEventId { get; private set; } = string.Empty;
    public string? ProviderSessionId { get; private set; }
    public bool SignatureValid { get; private set; }
    public DateTime ReceivedAtUtc { get; private set; } = DateTime.UtcNow;
    public DateTime? ProcessedAtUtc { get; private set; }
    public string? PayloadHash { get; private set; }
    public string? PayloadJson { get; private set; }
    public string? ProcessingError { get; private set; }

    private KycWebhookEvent() { }

    public KycWebhookEvent(string providerEventId, string? providerSessionId, bool signatureValid, string? payloadHash, string? payloadJson)
    {
        ProviderEventId = providerEventId;
        ProviderSessionId = providerSessionId;
        SignatureValid = signatureValid;
        PayloadHash = payloadHash;
        PayloadJson = payloadJson;
    }
}
