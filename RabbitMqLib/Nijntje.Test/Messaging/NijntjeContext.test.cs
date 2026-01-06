using System.Collections.Concurrent;
using Moq;
using Nijntje.Config;
using Nijntje.Test.Helpers;
using RabbitMQ.Client;

namespace Nijntje.Test.Messaging;

[TestClass]
public class NijntjeContext_test
{
    [TestMethod]
    public void NijntjeContext_ShouldSetQueueAndExchangeName_OnCreation()
    {
        // Arrange
        var mockOptions = CreateOptions();
        mockOptions.Setup(f =>  f.QueueName ).Returns("queueName");
        mockOptions.Setup(f => f.ExchangeName).Returns("exchangeName");
        
        // Act
        var sud = new NijntjeContext(mockOptions.Object);
        
        // Assert
        Assert.AreEqual("queueName", sud.QueueName);
        Assert.AreEqual("exchangeName", sud.ExchangeName);
    }

    [TestMethod]
    public void NijntjeContext_ShouldCreateConnection_OnGet()
    {
        // Arrange
        var mockOptions = CreateOptions();
        mockOptions.Setup(f =>  f.QueueName ).Returns("queueName");
        mockOptions.Setup(f => f.ExchangeName).Returns("exchangeName");
        var sud = new NijntjeContext(mockOptions.Object);
        
        // Act
        var result = sud.Connection;
        
        // Assert
        Assert.IsInstanceOfType<IConnection>(result);
        Assert.IsInstanceOfType(result, typeof(IConnection));
    }
    
    [TestMethod]
    public void Connection_ShouldBeThreadSafe()
    {
        // Arrange
        var mockConnection = new Mock<IConnection>();
        mockConnection.Setup(c => c.IsOpen).Returns(true);

        var mockFactory = new Mock<IConnectionFactory>();
        mockFactory.Setup(f => f.CreateConnectionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockConnection.Object);

        var mockOptions = new Mock<INijntjeOptions>();
        mockOptions.Setup(o => o.CreateFactory()).Returns(mockFactory.Object);   

        var context = new NijntjeContext(mockOptions.Object);

        var results = new ConcurrentBag<IConnection>();

        // Act
        Parallel.For(0, 10, _ =>
        {
            results.Add(context.Connection);
        });

        // Assert
        Assert.AreEqual(10, results.Count);
        Assert.IsTrue(results.All(c => c == mockConnection.Object));
        mockFactory.Verify(f => f.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [TestMethod]
    public void Channel_ShouldBeCreatedWithCorrectExchange()
    {
        // Arrange
        var channelMock = new Mock<IChannel>();
        var connectionMock = new Mock<IConnection>();
        var mockOptions = new Mock<INijntjeOptions>();
        mockOptions.Setup(f =>  f.QueueName ).Returns("queueName");
        mockOptions.Setup(f => f.ExchangeName).Returns("exchangeName");
        mockOptions.Setup(f => f.Durable).Returns(true);
        var mockFactory = new Mock<IConnectionFactory>();
        
        connectionMock
            .Setup(c => c.CreateChannelAsync(It.IsAny<CreateChannelOptions>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(channelMock.Object);
        mockFactory.Setup(f => f.CreateConnectionAsync(
            It.IsAny<CancellationToken>())).ReturnsAsync(connectionMock.Object);
        mockOptions.Setup(o => o.CreateFactory()).Returns(mockFactory.Object);   

        var context = new NijntjeContext(mockOptions.Object);

        // Act
        context.CreateChannel();

        // Arrange
        channelMock.Verify(channel => channel.ExchangeDeclareAsync(
            "exchangeName",  
            ExchangeType.Topic,     
            true,                   
            false,                 
            It.IsAny<IDictionary<string, object?>>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [TestMethod]
    public void Dispose_ShouldDisposeConnection_WhenCalled()
    {
        // Arrange
        var mockConnection = new Mock<IConnection>();
        var mockOptions = new Mock<INijntjeOptions>();
        var mockFactory = new Mock<IConnectionFactory>();
        mockFactory.Setup(f => f.CreateConnectionAsync(
            It.IsAny<CancellationToken>())).ReturnsAsync(mockConnection.Object);
        mockOptions.Setup(o => o.CreateFactory()).Returns(mockFactory.Object);   

        var context = new NijntjeContext(mockOptions.Object);

        // Act
        context.Dispose();

        // Assert
        mockConnection.Verify(c => c.Dispose(), Times.Once);
    }
    
    [TestMethod]
    public void Dispose_ShouldBeSafeToCallMultipleTimes()
    {
        // Arrange
        var mockConnection = new Mock<IConnection>();
        var mockOptions = new Mock<INijntjeOptions>();
        var mockFactory = new Mock<IConnectionFactory>();
        mockFactory.Setup(f => f.CreateConnectionAsync(
            It.IsAny<CancellationToken>())).ReturnsAsync(mockConnection.Object);
        mockOptions.Setup(o => o.CreateFactory()).Returns(mockFactory.Object);   

        var context = new NijntjeContext(mockOptions.Object);

        // Act
        context.Dispose();
        context.Dispose();
        // Assert
        mockConnection.Verify(c => c.Dispose(), Times.Exactly(2));
    }

    private static Mock<INijntjeOptions> CreateOptions()
    {
        var mockConnection = new Mock<IConnection>();
        mockConnection.Setup(c => c.IsOpen).Returns(true);

        var mockFactory = new Mock<IConnectionFactory>();
        mockFactory.Setup(f => f.CreateConnectionAsync(It.IsAny<CancellationToken>())).ReturnsAsync(mockConnection.Object);

        var mockOptions = new Mock<INijntjeOptions>();
        mockOptions.Setup(o => o.CreateFactory()).Returns(mockFactory.Object);   
        
        return mockOptions;
    }
}