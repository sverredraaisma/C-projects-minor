using Nijntje.Core.Models;

namespace Nijntje.Core.Controllers;

internal interface IBasicSender : IDisposable, IAsyncDisposable
{
    Task SendAsync(EventMessage message);
}