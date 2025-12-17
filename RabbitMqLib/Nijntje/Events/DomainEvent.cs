namespace Nijntje.Events;

public class DomainEvent
{
    public DateTime Timestamp { get; init; }
    public Guid CorrelationId { get; }

    public DomainEvent(Guid correlationId)
    {
        Timestamp = DateTime.UtcNow;
        CorrelationId = correlationId;
    }
}