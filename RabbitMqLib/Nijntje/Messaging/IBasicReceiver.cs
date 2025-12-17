using Nijntje.Events;

namespace Nijntje;

public interface IBasicReceiver: IDisposable
{
    Task SetupQueueAsync(IEnumerable<string> topics);
    Task StartReceivingAsync(Action<EventMessage> handler);
}