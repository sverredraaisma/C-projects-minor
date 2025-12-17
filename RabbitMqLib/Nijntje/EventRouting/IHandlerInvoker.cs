using Nijntje.Events;

namespace Nijntje.EventRouting;

public interface IHandlerInvoker
{
    string Topic { get; }
    Task Dispatch(EventMessage message);
}