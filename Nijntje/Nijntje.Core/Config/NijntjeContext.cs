using RabbitMQ.Client;

namespace Nijntje.Core.Config;

public class NijntjeContext(INijntjeOptions options) : INijntjeContext
{
    private readonly Lock _lock = new();
    private IConnection? _connection;
    public IConnection Connection
    {
        get
        {
            if (_connection != null) return _connection;
            lock (_lock)
            {
                _connection ??= options.CreateFactory().CreateConnectionAsync().Result;
            }

            return _connection;
        }
    }

    public string ExchangeName { get; } = options.ExchangeName;
    public string QueueName { get; } = options.QueueName;
    
    public IChannel CreateChannel()
    {
        var channel = Connection.CreateChannelAsync().Result;

        channel.ExchangeDeclareAsync(
            exchange: ExchangeName,
            type: ExchangeType.Topic,
            durable: true,
            autoDelete: false
        ).Wait();
        
        return channel;
    }
    
    public void Dispose()
    {
        _connection?.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection == null) return;
        await _connection.DisposeAsync();
    }
}