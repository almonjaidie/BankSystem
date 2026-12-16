using BankSystem.Domain.Common;
using BankSystem.Domain.Enums;

namespace BankSystem.Domain.Entities;

public sealed class KycVerification : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public string Provider { get; private set; } = "Didit";
    public string? ProviderSessionId { get; private set; }
    public string? ProviderWorkflowId { get; private set; }
    public KycStatus Status { get; private set; } = KycStatus.PendingSession;
    public string? ReasonCode { get; private set; }
    public string? FailureReason { get; private set; }
    public DateTime? SubmittedAtUtc { get; private set; }
    public DateTime? DecidedAtUtc { get; private set; }
    public string? LastProviderEventId { get; private set; }

    public Customer? Customer { get; private set; }

    private KycVerification() { }

    public KycVerification(Guid customerId, string? providerSessionId = null, string? providerWorkflowId = null)
    {
        CustomerId = customerId;
        ProviderSessionId = providerSessionId;
        ProviderWorkflowId = providerWorkflowId;
    }
}
