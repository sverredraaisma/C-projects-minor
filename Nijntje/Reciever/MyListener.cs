using Nijntje.Core.Attributes;

namespace Reciever;

[EventListener]
public class MyListener
{
    public IEnumerable<string> Topics { get; } = [];
    
    [Handler("MVM.BasicSenderDemo.WorldGreeted")]
    public void Route(ToBeRecievedEvent recievedEvent)
    {
        Console.WriteLine($"body = {recievedEvent.Message}");
        Console.WriteLine($"correlationId = {recievedEvent.CorrelationId}");
        Console.WriteLine($"timeStamp = {recievedEvent.Timestamp}");
    }
}