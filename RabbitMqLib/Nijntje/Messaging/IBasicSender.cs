using Nijntje.Events;

namespace Nijntje;

public interface IBasicSender: IDisposable
{
    Task SendAsync(EventMessage message);
}