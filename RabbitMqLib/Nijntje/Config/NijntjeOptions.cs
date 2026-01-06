using RabbitMQ.Client;

namespace Nijntje.Config;

public class NijntjeOptions: INijntjeOptions
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";

    public string ExchangeName { get; set; }
    public string QueueName { get; set; }
    public bool Durable { get; set; } = true;
    
    public IConnectionFactory CreateFactory()
    {
        return new ConnectionFactory { 
            HostName = HostName,    
            Port = Port,
            UserName = UserName,
            Password = Password 
        };
    }

    public static NijntjeOptions GetFromEnvironment()
    {
        return new NijntjeOptions
        {
            ExchangeName = Environment.GetEnvironmentVariable("Nijntje_ExchangeName") ?? "MVM.DefaultExchange",
            QueueName    = Environment.GetEnvironmentVariable("Nijntje_QueueName") ?? "MVM.DefaultQueue",
            HostName     = Environment.GetEnvironmentVariable("Nijntje_HostName") ?? "localhost",
            Port         = int.TryParse(Environment.GetEnvironmentVariable("Nijntje_Port"), out var port) ? port : 5672,
            UserName     = Environment.GetEnvironmentVariable("Nijntje_UserName") ?? "admin",
            Password     = Environment.GetEnvironmentVariable("Nijntje_Password") ?? "admin"
        };
    }
}