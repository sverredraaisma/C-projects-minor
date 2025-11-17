using Core.Models;

namespace Core.Services;

public interface INijntjePublisher : IDisposable, IAsyncDisposable
{
    Task Publish<T>(string topic, T evt) where T : DomainEvent;
}