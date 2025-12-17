using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Nijntje.Config;
using Nijntje.Events;
using Nijntje.Exceptions;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

namespace Nijntje.Test.Messaging;

    
[TestClass]    
[DoNotParallelize]
public class BasicReceiver_test
{
    private Mock<IChannel> _channelMock;
    private Mock<INijntjeContext> _contextMock;
    private Mock<ILogger<BasicReceiver>> _loggerMock;

    [TestInitialize]
    public void Setup()
    {
        _channelMock = new Mock<IChannel>();
        _contextMock = new Mock<INijntjeContext>();
        _loggerMock = new Mock<ILogger<BasicReceiver>>();

        _contextMock.Setup(c => c.CreateChannel()).Returns(_channelMock.Object);
        _contextMock.Setup(c => c.QueueName).Returns("test-queue");
        _contextMock.Setup(c => c.ExchangeName).Returns("test-exchange");
    }
    
    [TestCleanup]
    public void Cleanup()
    {
        Log.Services = null;
    }
    
    [TestMethod]
    public void SetupQueueAsync_NoTopics_LogsInformation()
    {
        // Arrange
        Log.Services = new ServiceCollection()
            .AddSingleton(_loggerMock.Object)
            .BuildServiceProvider();
        
        var receiver = new BasicReceiver(_contextMock.Object);

        // Act
        receiver.SetupQueueAsync(Array.Empty<string>()).Wait();

        // Assert
        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("No topics provided")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }
    
    [TestMethod]
    public void StartReceivingAsync_AlreadyStarted_ThrowsAndLogsError()
    {
        // Arrange
        Log.Services = new ServiceCollection()
            .AddSingleton(_loggerMock.Object)
            .BuildServiceProvider();
        var receiver = new BasicReceiver(_contextMock.Object);
        _channelMock.Setup(c => c.IsOpen).Returns(true);
        _channelMock.Setup(c => c.CurrentQueue).Returns("queue");

        // Act & Assert
        receiver.StartReceivingAsync(new Mock<Action<EventMessage>>().Object).Wait();
        Assert.ThrowsExceptionAsync<NijntjeException>(() => receiver.StartReceivingAsync(new Mock<Action<EventMessage>>().Object)).Wait();

        _loggerMock.Verify(
            x => x.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Can't start second receiver")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Once);
    }
    [TestMethod]
    public async Task StartReceivingAsync_ChannelClosed_ThrowsBrokerUnreachableException()
    {
        // Arrange
        _channelMock.Setup(c => c.IsOpen).Returns(false);
        var receiver = new BasicReceiver(_contextMock.Object);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<BrokerUnreachableException>(() => receiver.StartReceivingAsync(_ => { }));
    }

    [TestMethod]
    public async Task StartReceivingAsync_QueueNotOpen_ThrowsNijntjeException()
    {
        // Arrange
        _channelMock.Setup(c => c.IsOpen).Returns(true);
        _channelMock.Setup(c => c.CurrentQueue).Returns((string)null);
        var receiver = new BasicReceiver(_contextMock.Object);

        // Act & Assert
        await Assert.ThrowsExceptionAsync<NijntjeException>(() => receiver.StartReceivingAsync(_ => { }));
    }
}