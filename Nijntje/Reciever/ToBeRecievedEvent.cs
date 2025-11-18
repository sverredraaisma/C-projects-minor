using Nijntje.Core.Models;

namespace Reciever;

public class ToBeRecievedEvent(Guid correlationId) : DomainEvent(correlationId)
{
    public string Message { get; set; } = "";
}