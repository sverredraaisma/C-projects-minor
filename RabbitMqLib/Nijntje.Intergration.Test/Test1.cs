using System.Text;
using Nijntje.Config;
using Nijntje.EventRouting;
using Nijntje.Events;
using Testcontainers.RabbitMq;

namespace Nijntje.Intergration.Test;

public class KlantGeregistreerd: DomainEvent
{
    public string Naam { get; set; }
    
    public KlantGeregistreerd(Guid correlationId) : base(correlationId)
    {
    }
}

[TestClass]
public sealed class Test1
{
    private static RabbitMqContainer _rabbitMqContainer;

    [ClassInitialize]
    public static async Task Setup(TestContext context)
    {
        _rabbitMqContainer = new RabbitMqBuilder()
            .WithImage("rabbitmq:3.13-management")   // of 3.12, 3.11
            .WithUsername("guest")
            .WithPassword("guest")
            .WithPortBinding(5672, true)              // automatisch vrije poort
            .Build();

        await _rabbitMqContainer.StartAsync();
    }

    [ClassCleanup]
    public static async Task Teardown()
    {
        await _rabbitMqContainer.DisposeAsync();
    }

    [TestMethod]
    public async Task SendAsync_SendsMessageToRabbitMQ()
    {
        // Arrange
        var options = new NijntjeOptions();
        var context = new NijntjeContext(options);
        var sender = new NijntjePublisher(context);

        var message = new KlantGeregistreerd(Guid.NewGuid());

        // Act
        await sender.PublishAsync("my.topic", message);

        // Assert — open een consumer om te checken
        var channel = context.CreateChannel();
        var result = await channel.BasicGetAsync("test-q", autoAck: true);

        Assert.IsNotNull(result);
        Assert.Equals("Hello!", Encoding.Unicode.GetString(result.Body.ToArray()));
    }
}

