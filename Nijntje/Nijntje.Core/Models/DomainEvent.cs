namespace Nijntje.Core.Models;

public class DomainEvent(Guid correlationId)
{
    public DateTime Timestamp { get; } = DateTime.UtcNow;
    public Guid CorrelationId { get; } = correlationId;
}