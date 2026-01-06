using System.Text;
using Microsoft.Extensions.Logging;
using Nijntje.Config;
using Nijntje.Events;
using Nijntje.Exceptions;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

namespace Nijntje;

public class BasicReceiver(INijntjeContext context) : IBasicReceiver
{
    private readonly ILogger<BasicReceiver> _logger = Log.For<BasicReceiver>();
    private readonly IChannel _channel = context.CreateChannel();

    private readonly SemaphoreSlim _receiverLock = new(1, 1);

    public async Task SetupQueueAsync(IEnumerable<string> topics)
    {
        topics = topics.ToList();
        
        if (!topics.Any())
        {
            _logger.LogWarning("No topics provided");
        }
        
        var queueConfig = await _channel.QueueDeclareAsync(
            queue: context.QueueName,
            durable: context.Durable,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var bindings = 
            topics.Select(
                topic => _channel.QueueBindAsync(
                    queue: queueConfig, 
                    exchange: context.ExchangeName, 
                    routingKey: topic
                ));

        await Task.WhenAll(bindings);
    }

    public async Task StartReceivingAsync(Action<EventMessage> handler)
    {
        if (!await _receiverLock.WaitAsync(0))
        {
            _logger.LogError("Can't start second receiver");
            throw new NijntjeException("Receiver has already been started");
        }

        if (!_channel.IsOpen)
        {
            _logger.LogError("Broker is unreachable");
            throw new BrokerUnreachableException(new Exception("Broker is unreachable"));
        }

        if (_channel.CurrentQueue == null || !_channel.IsOpen)
        {
            _logger.LogError("Queue is not open");
            throw new NijntjeException("Queue is not open");
        }

        var consumer = new AsyncEventingBasicConsumer(_channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            byte[] body = ea.Body.ToArray();

            EventMessage message = new EventMessage(
                ea.RoutingKey,
                Encoding.Unicode.GetString(body)
            );
            try
            {
                await Task.Run(() => handler(message));
                await _channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
            }
            catch (Exception e)
            {
                _logger.LogError("{error message}", e.Message);
                await _channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                _logger.LogWarning("Requeue event for {topic}", ea.RoutingKey );
            }
        };

        await _channel.BasicConsumeAsync(
            queue: context.QueueName,
            autoAck: false,
            consumer: consumer
            );
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _channel.Dispose();
        }
    }
}