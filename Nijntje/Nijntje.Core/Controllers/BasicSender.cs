using System.Text;
using Nijntje.Core.Config;
using Nijntje.Core.Models;
using RabbitMQ.Client;

namespace Nijntje.Core.Controllers;

internal class BasicSender(INijntjeContext context) : IBasicSender
{
    private readonly IChannel _channel = context.CreateChannel();
    
    public async Task SendAsync(EventMessage message)
    {
        await _channel.BasicPublishAsync(
            exchange: context.ExchangeName,
            routingKey: message.Topic,
            mandatory: false,
            basicProperties: new BasicProperties(),
            body: Encoding.Unicode.GetBytes(message.Body)
        );
    }

    public void Dispose()
    {
        _channel.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _channel.DisposeAsync();
    }
}