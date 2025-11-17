using Core.Models;

namespace Core.Controllers;

internal interface IBasicReceiver : IDisposable, IAsyncDisposable
{
    Task SetupQueueAsync(IEnumerable<string> topics);
    Task StartReceivingAsync(Action<EventMessage> handler);
    Task StartReceivingAsync(Func<EventMessage, Task> asyncHandler);
}