using Microsoft.Extensions.Logging;
using Nijntje.Config;
using Polly;
using RabbitMQ.Client;

namespace Nijntje;

public class NijntjeContext : INijntjeContext
{
    private readonly ILogger<NijntjeContext> _logger = Log.For<NijntjeContext>();
    private readonly INijntjeOptions _options;
    private IConnection? _connection;
    public string ExchangeName { get; }
    public string QueueName { get; }
    public bool Durable => _options.Durable;
    private readonly Lock _lock = new ();
    public IConnection Connection {
        get
        {
            if (_connection is { IsOpen: true }) return _connection;
            lock (_lock)
            {
                if (_connection is not { IsOpen: true })
                {
                    Policy policy = Policy
                        .Handle<Exception>()
                        .WaitAndRetry(5, _ => TimeSpan.FromSeconds(3));

                    policy.Execute(() =>
                    {
                        _connection = _options.CreateFactory().CreateConnectionAsync().Result;
                    });
                }
            }
            return _connection;
        }
    }
    
    public NijntjeContext(INijntjeOptions options)
    {
        _options = options;
        ExchangeName = _options.ExchangeName;
        QueueName = _options.QueueName;
    }

    public IChannel CreateChannel()
    {
        _logger.LogDebug("Creating channel");
        
        var channel = Connection.CreateChannelAsync().Result;
        _logger.LogInformation("Channel created");
        channel.ExchangeDeclareAsync(exchange: ExchangeName, type: ExchangeType.Topic, durable: _options.Durable);        
        return channel;
    }
    
    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing) {
        if (disposing) {
            Connection.Dispose();
        }
    }
}