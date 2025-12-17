using System.Text;
using Microsoft.Extensions.Logging;
using Nijntje.Config;
using Nijntje.Events;
using RabbitMQ.Client;

namespace Nijntje;

internal class BasicSender: IBasicSender
{
    private readonly ILogger<BasicSender> _logger = Log.For<BasicSender>();
    private readonly INijntjeContext _context;
    private readonly IChannel _channel;

    public BasicSender(INijntjeContext context)
    {
        _context = context;
        _channel = context.CreateChannel();
    }

    public async Task SendAsync(EventMessage message)
    {
        _logger.LogDebug("Sending event with to {topic}", message.Topic);
        
        await _channel.BasicPublishAsync(
                exchange: _context.ExchangeName, 
                routingKey: message.Topic, 
                body: Encoding.Unicode.GetBytes(message.Body)
                ); 
        
        _logger.LogInformation("Sent event: on Exchange[{exchange}] to Routingkey[{topic}]",
            _context.ExchangeName, 
            message.Topic);
        
    }
    
    public void Dispose() {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing) {
        if (disposing) {
            _channel.Dispose();
        }
    }
}