using RabbitMQ.Client;

namespace Core.Config;

public interface INijntjeContext : IDisposable, IAsyncDisposable
{
    IConnection Connection { get; }
    string ExchangeName { get; }
    string QueueName { get; }

    IChannel CreateChannel();
}