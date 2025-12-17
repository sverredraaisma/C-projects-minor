using System.Text.Json;
using Microsoft.Extensions.Logging;
using Nijntje.Config;
using Nijntje.Events;

namespace Nijntje.EventRouting;

public class NijntjePublisher: INijntjePublisher
{
    private readonly ILogger<NijntjePublisher> _logger = Log.For<NijntjePublisher>();
    private readonly IBasicSender _sender;

    public NijntjePublisher(INijntjeContext context)
        : this(new BasicSender(context)) { }
    internal NijntjePublisher(IBasicSender sender)
    {
        _sender = sender;
    }

    public async Task PublishAsync<T>(string topic, T evt) where T : DomainEvent
    {
        _logger.LogInformation(
            "Publishing event {EventType} to topic {Topic} with CorrelationId {CorrelationId}",
            typeof(T).Name,
            topic,
            evt.CorrelationId
        );
        
        string serializedEvent = JsonSerializer.Serialize(evt);
        var message = new EventMessage(topic, serializedEvent);
        
        _logger.LogDebug(
            "Serialized event payload for {EventType} (CorrelationId {CorrelationId}): {Payload}",
            typeof(T).Name,
            evt.CorrelationId,
            serializedEvent
        );

        await _sender.SendAsync(message);
    }
}