using RabbitMQ.Client;

namespace Nijntje.Core.Config;

public interface INijntjeContext : IDisposable, IAsyncDisposable
{
    IConnection Connection { get; }
    string ExchangeName { get; }
    string QueueName { get; }

    IChannel CreateChannel();
}