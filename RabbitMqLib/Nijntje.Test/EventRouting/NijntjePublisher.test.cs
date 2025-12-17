using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Moq;
using Nijntje.Config;
using Nijntje.EventRouting;
using Nijntje.Events;

namespace Nijntje.Test.EventRouting;

[TestClass]
[DoNotParallelize]
public class NijntjePublisher_test
{
    private Mock<IBasicSender> _senderMock;
    private Mock<ILogger<NijntjePublisher>> _loggerMock;
    
    [TestInitialize]
    public void Setup()
    {
        _senderMock = new Mock<IBasicSender>();
        _loggerMock = new Mock<ILogger<NijntjePublisher>>();
    }

    [TestCleanup]
    public void Cleanup()
    {
        Log.Services = null;
    }

    private class TestEvent : DomainEvent
    {
        public string Name { get; set; }

        public TestEvent(Guid correlationId) : base(correlationId)
        {
        }
    }

    [TestMethod]
    public void Publish_CallsSenderWithCorrectMessage()
    {
        // Arrange
        Log.Services = new ServiceCollection()
            .AddSingleton(_loggerMock.Object)
            .BuildServiceProvider();
        var _publisher = new NijntjePublisher(_senderMock.Object);
        var correlationId = Guid.NewGuid();
        var testEvent = new TestEvent(correlationId) { Name = "Test" };
        EventMessage capturedMessage = null;

        _senderMock
            .Setup(s => s.SendAsync(It.IsAny<EventMessage>()))
            .Callback<EventMessage>(msg => capturedMessage = msg)
            .Returns(Task.CompletedTask);

        // Act
        _publisher.PublishAsync("test-topic", testEvent).Wait();

        // Assert
        Assert.IsNotNull(capturedMessage);
        Assert.AreEqual("test-topic", capturedMessage.Topic);

        var deserialized = JsonSerializer.Deserialize<TestEvent>(capturedMessage.Body);
        Assert.IsNotNull(deserialized);
        Assert.AreEqual(testEvent.CorrelationId, deserialized.CorrelationId);
        Assert.AreEqual(testEvent.Name, deserialized.Name);
    }

    [TestMethod]
    public void Publish_LogsInformationAndDebug()
    {
        // Arrange
        Log.Services = new ServiceCollection()
            .AddSingleton(_loggerMock.Object)
            .BuildServiceProvider();
        var _publisher = new NijntjePublisher(_senderMock.Object);
        var testEvent = new TestEvent(Guid.NewGuid());

        // Act
        _publisher.PublishAsync("my-topic", testEvent).Wait();

        // Assert Info log
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Publishing event")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);

        // Assert Debug log
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Debug,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Serialized event payload")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }

    [TestMethod]
    public void Publish_ThrowsIfSenderFails()
    {
        // Arrange
        Log.Services = new ServiceCollection()
            .AddSingleton(_loggerMock.Object)
            .BuildServiceProvider();
        var _publisher = new NijntjePublisher(_senderMock.Object);

        var testEvent = new TestEvent(Guid.NewGuid());
        _senderMock
            .Setup(s => s.SendAsync(It.IsAny<EventMessage>()))
            .ThrowsAsync(new Exception("Send failed"));

        // Act & Assert
        var ex = Assert.ThrowsException<AggregateException>(() =>  _publisher.PublishAsync("topic", testEvent).Wait());
        Assert.IsTrue(ex.InnerException.Message.Contains("Send failed"));
    }
}