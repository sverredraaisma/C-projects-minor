using RabbitMQ.Client;

namespace Core.Config;

public class NijntjeOptions : INijntjeOptions
{
    public string HostName { get; set; } = "localhost";
    public int Port { get; set; } = 5672;
    public string UserName { get; set; } = "guest";
    public string Password { get; set; } = "guest";
    
    public required string ExchangeName { get; set; }
    public string QueueName { get; set; } = "MVM.BasicReceiverDemo.Queue";
    
    public IConnectionFactory CreateFactory()
    {
        return new ConnectionFactory
        {
            HostName = HostName,
            Port = Port,
            UserName = UserName,
            Password = Password,
        };
    }
}