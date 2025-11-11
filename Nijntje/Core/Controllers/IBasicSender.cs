using Core.Models;

namespace Core.Controllers;

public interface IBasicSender : IDisposable, IAsyncDisposable
{
    Task SendAsync(EventMessage message);
}