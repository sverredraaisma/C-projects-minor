using System.Text;
using Microsoft.Extensions.Logging;
using Nijntje.Core.Config;
using Nijntje.Core.Exceptions;
using Nijntje.Core.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Nijntje.Core.Controllers;

internal class BasicReceiver(INijntjeContext context, ILogger<BasicReceiver> _logger) : IBasicReceiver
{
    private readonly IChannel _channel = context.CreateChannel();
    private readonly Lock _lock = new();
    private bool _settingUpQueue;
    private string? _queueName;
    private AsyncEventingBasicConsumer? _consumer;
    
    public async Task SetupQueueAsync(IEnumerable<string> topics)
    {
        lock (_lock)
        {
            if (_settingUpQueue)
            {
                throw new NijntjeException("Queue can only be set up once");
            }
            _settingUpQueue = true;
        }
        
        var queueDeclareOk = await _channel.QueueDeclareAsync(context.QueueName, true, false, false);
        _queueName = queueDeclareOk.QueueName;

        var hasTopic = false;
        foreach (var topic in topics)
        {
            hasTopic = true;
            await _channel.QueueBindAsync(_queueName, context.ExchangeName, topic);
        }

        if (!hasTopic)
        {
            _logger.LogWarning("Queue {queueName} has no topics", _queueName);
        }
    }

    public async Task StartReceivingAsync(Action<EventMessage> handler)
    {
        await StartReceivingAsync(
            message => Task.Run(
                () => handler.Invoke(message)));
    }
    
    public async Task StartReceivingAsync(Func<EventMessage, Task> handler)
    {
        if (_queueName == null) throw new NijntjeException("Queue has to be setup before receiving can start");
        
        lock (_lock)
        {
            if (_consumer != null) throw new NijntjeException("It is not allowed to start receiving multiple times");
            _consumer = new AsyncEventingBasicConsumer(_channel);
        }
        
        _consumer.ReceivedAsync += async (_, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.Unicode.GetString(body);

            try
            {
                await handler.Invoke(new EventMessage(ea.RoutingKey, message));
                await _channel.BasicAckAsync(ea.DeliveryTag, false);
            }
            catch (Exception)
            {
                await _channel.BasicNackAsync(ea.DeliveryTag, false, true);
                throw;
            }
        };

        await _channel.BasicConsumeAsync(
            _queueName!,
            false,
            _consumer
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
