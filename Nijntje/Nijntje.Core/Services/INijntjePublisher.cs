using Nijntje.Core.Models;

namespace Nijntje.Core.Services;

public interface INijntjePublisher : IDisposable, IAsyncDisposable
{
    Task Publish<T>(string topic, T evt) where T : DomainEvent;
}