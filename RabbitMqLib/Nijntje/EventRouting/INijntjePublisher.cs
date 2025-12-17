using Nijntje.Events;

namespace Nijntje.EventRouting;

public interface INijntjePublisher
{
    Task PublishAsync<T>(string topic, T evt) where T : DomainEvent;
}