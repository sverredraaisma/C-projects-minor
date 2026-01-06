using RabbitMQ.Client;

namespace Nijntje.Config;

public interface INijntjeOptions
{
    string HostName {get; set; }
    int Port {get; set; }
    string UserName {get; set; }
    public string Password {get; set; }
    
    string ExchangeName {get; set; }
    string QueueName {get; set; }
    bool Durable { get; set; }
    
    IConnectionFactory CreateFactory();
}