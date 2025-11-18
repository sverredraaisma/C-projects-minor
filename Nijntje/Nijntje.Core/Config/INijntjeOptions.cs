using RabbitMQ.Client;

namespace Nijntje.Core.Config;

public interface INijntjeOptions
{
    string HostName { get; set; }
    int Port { get; set; }
    string UserName { get; set; }
    string Password { get; set; }

    string ExchangeName { get; set; }
    string QueueName { get; set; }

    IConnectionFactory CreateFactory();
}