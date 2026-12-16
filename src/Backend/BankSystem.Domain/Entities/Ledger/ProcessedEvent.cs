namespace BankSystem.Domain.Entities.Ledger;

public sealed class ProcessedEvent
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string EventId { get; private set; } = string.Empty;
    public string Processor { get; private set; } = string.Empty;
    public DateTime ProcessedAtUtc { get; private set; } = DateTime.UtcNow;

    private ProcessedEvent() { }

    public ProcessedEvent(string eventId, string processor)
    {
        EventId = eventId;
        Processor = processor;
    }
}
