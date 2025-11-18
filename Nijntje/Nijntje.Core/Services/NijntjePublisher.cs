using System.Text.Json;
using Nijntje.Core.Config;
using Nijntje.Core.Controllers;
using Nijntje.Core.Models;

namespace Nijntje.Core.Services;

public class NijntjePublisher : INijntjePublisher
{
    private readonly IBasicSender _sender;

    public NijntjePublisher(INijntjeContext context)
        : this(new BasicSender(context)) { }
    internal NijntjePublisher(IBasicSender sender)
    {
        _sender = sender;
    }

    public async Task Publish<T>(string topic, T evt) where T : DomainEvent
    {
        var serializedMessage = JsonSerializer.Serialize(evt);

        var eventMessage = new EventMessage(topic, serializedMessage);

        await _sender.SendAsync(eventMessage);
    }

    public void Dispose()
    {
        _sender.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _sender.DisposeAsync();
    }
}