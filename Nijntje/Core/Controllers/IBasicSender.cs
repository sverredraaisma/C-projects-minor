using Core.Models;

namespace Core.Controllers;

internal interface IBasicSender : IDisposable, IAsyncDisposable
{
    Task SendAsync(EventMessage message);
}