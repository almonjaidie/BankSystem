using BankSystem.Domain.Common;

namespace BankSystem.Domain.Entities;

public sealed class AuditLog : BaseEntity
{
    public Guid? ActorUserId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public string? EntityId { get; private set; }
    public string? CorrelationId { get; private set; }
    public string? IpAddress { get; private set; }
    public string? UserAgent { get; private set; }
    public string? MetadataJson { get; private set; }

    private AuditLog() { }

    public AuditLog(string action, string entityType, string? entityId = null, Guid? actorUserId = null, string? correlationId = null, string? metadataJson = null)
    {
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        ActorUserId = actorUserId;
        CorrelationId = correlationId;
        MetadataJson = metadataJson;
    }
}
