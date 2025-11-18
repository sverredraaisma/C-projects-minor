using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Nijntje.Core.Attributes;
using Nijntje.Core.Builder;
using Nijntje.Core.Config;
using Nijntje.Core.Models;
using Nijntje.Core.Services;
using RabbitMQ.Client;
using Testcontainers.RabbitMq;

namespace Nijntje.Core.Integration.Test;

public class ReceiverTest : IAsyncLifetime
{
    private RabbitMqContainer _rabbitMqContainer = null!;
    private INijntjeOptions _options = null!;
    private DomainEvent? _receivedMessage;
    private IConnection _connection = null!;
    private IChannel _channel = null!;
    private IServiceProvider _serviceProvider = null!;
    private readonly ManualResetEventSlim _messageReceivedEvent = new(false);
    private IHostedService? _hostedService;

    public async Task InitializeAsync()
    {
        _rabbitMqContainer = new RabbitMqBuilder()
            .WithImage("rabbitmq:4.2")
            .WithUsername("guest")
            .WithPassword("guest")
            .Build();

        await _rabbitMqContainer.StartAsync();

        _options = new NijntjeOptions()
        {
            ExchangeName = "test.exchange",
            QueueName = "test.queue",
            HostName = _rabbitMqContainer.Hostname,
            Port = _rabbitMqContainer.GetMappedPublicPort(),
            UserName = "guest",
            Password = "guest"
        };

        var factory = _options.CreateFactory();
        
        _connection = await factory.CreateConnectionAsync();
        _channel = await _connection.CreateChannelAsync();
        
        var eventListener = new TestMessageEventListener();
        var services = new ServiceCollection();
        services.AddSingleton(eventListener);
        services.AddNijntje(_options);
        services.AddLogging(builder => builder.AddConsole());

        _serviceProvider = services.BuildServiceProvider();

        eventListener.MessageReceived += (message) =>
        {
            _receivedMessage = message;
            _messageReceivedEvent.Set();
        };
        
        var nijntjeHostedService = _serviceProvider.GetRequiredService<IHostedService>();
        _hostedService = nijntjeHostedService;
        
        await nijntjeHostedService.StartAsync(CancellationToken.None);
    }

    public async Task DisposeAsync()
    {
        if (_hostedService != null) await _hostedService.StopAsync(CancellationToken.None);
        _messageReceivedEvent.Dispose();
        _connection.Dispose();
        _channel.Dispose();
        await _rabbitMqContainer.DisposeAsync();
    }

    [Fact]
    public async Task Receiver_ShouldReceiveMessage_WhenMessageIsSentToQueue()
    {
        // Arrange
        var testEvent = new TestMessage(Guid.NewGuid());

        // Act
        var body = System.Text.Encoding.Unicode.GetBytes(JsonSerializer.Serialize(testEvent));
        await _channel.BasicPublishAsync(exchange: "test.exchange", routingKey: "test.topic", body: body);

        // Assert
        var received = _messageReceivedEvent.Wait(TimeSpan.FromSeconds(10));
        Assert.True(received, "Message was not received within the timeout period");
        Assert.Equal(testEvent.CorrelationId, _receivedMessage?.CorrelationId);
    }

    [Fact]
    public async Task Receiver_ShouldReceiveMessage_WhenMessageIsSendByPublisher()
    {
        // Arrange
        var testEvent = new TestMessage(Guid.NewGuid());
        var publisher = _serviceProvider.GetRequiredService<INijntjePublisher>();

        // Act
        await publisher.Publish("test.topic", testEvent);

        // Assert
        var received = _messageReceivedEvent.Wait(TimeSpan.FromSeconds(10));
        Assert.True(received, "Message was not received within the timeout period");
        Assert.Equal(testEvent.CorrelationId, _receivedMessage?.CorrelationId);
    }
}


[EventListener]
public class TestMessageEventListener
{
    public event Action<TestMessage>? MessageReceived;

    [Handler("test.topic")]
    public void HandleTestMessage(TestMessage message)
    {
        Console.WriteLine($"Received message with correlation id: {message.CorrelationId}");
        MessageReceived?.Invoke(message);
    }
}

public class TestMessage(Guid correlationId) : DomainEvent(correlationId);