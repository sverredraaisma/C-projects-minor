using RabbitMQ.Client;

namespace Nijntje;

public interface INijntjeContext : IDisposable
{
    IConnection Connection { get; }
    
    string ExchangeName { get; }
    string QueueName { get; }

    IChannel CreateChannel();
}