using Moq;
using Nijntje.Core.Config;
using RabbitMQ.Client;

namespace Nijntje.Core.Test.Config;

public class NijntjeContextTest
{
    private readonly Mock<INijntjeOptions> _options;
    private readonly Mock<IConnectionFactory> _connectionFactory;
    private readonly Mock<IConnection> _connection;
    private readonly Mock<IChannel> _channel;
    
    public NijntjeContextTest()
    {
        _options = new Mock<INijntjeOptions>();
        _connectionFactory = new Mock<IConnectionFactory>();
        _connection = new Mock<IConnection>();
        _channel = new Mock<IChannel>();
        
        _options
            .Setup(x => x.CreateFactory())
            .Returns(_connectionFactory.Object);
        _connectionFactory
            .Setup(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(_connection.Object);
        _connection
            .Setup(x => x.CreateChannelAsync(It.IsAny<CreateChannelOptions?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(_channel.Object);
    }

    [Fact]
    public void Connection_ShouldNotBeEstablishedOnCreation()
    {
        //Act
        var context = new NijntjeContext(_options.Object);
        
        //Assert
        _connectionFactory.Verify(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void Connection_ShouldBeEstablishedOnAccessingTheConnection()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        
        //Act
        var connection = context.Connection;
        
        //Assert
        _connectionFactory.Verify(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Connection_ShouldBeEstablishedOnGettingChannel()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        
        //Act
        var channel = context.CreateChannel();
        
        //Assert
        _connectionFactory.Verify(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Connection_ShouldOnlyBeCreatedOnce()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        
        //Act
        var connection1 = context.Connection;
        var connection2 = context.Connection;
        
        //Assert
        Assert.Equal(connection1, connection2);
        _connectionFactory.Verify(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
    
    [Fact]
    public async Task Connection_ShouldOnlyBeCreatedOnceAsync()
    {
        //Arrange
        var connectionTask = new Task<IConnection>(() => _connection.Object );
        _connectionFactory
            .Setup(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()))
            .Returns(connectionTask);
        var context = new NijntjeContext(_options.Object);
        
        //Act
        var task1 = Task.Run(() => context.Connection);
        var task2 = Task.Run(() => context.Connection);
        
        Thread.Sleep(10); //Make sure that the above tasks have both gotten to the lock
        
        connectionTask.Start();
        
        var connection1 = await task1;
        var connection2 = await task2;
        
        //Assert
        Assert.Equal(connection1, connection2);
        _connectionFactory.Verify(x => x.CreateConnectionAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CreateChannel_ShouldCreateTopicExchange_WithExchangeName()
    {
        //Arrange
        _options.Setup(x => x.ExchangeName).Returns("MVM.Test.Exchange");
        var context = new NijntjeContext(_options.Object);
        
        //Act
        var channel = context.CreateChannel();
        
        //Assert
        Assert.Equal(_channel.Object, channel);
        _connection.Verify(x => x.CreateChannelAsync(It.IsAny<CreateChannelOptions?>(), It.IsAny<CancellationToken>()), Times.Once);
        _channel.Verify(x => x.ExchangeDeclareAsync(
            "MVM.Test.Exchange", 
            ExchangeType.Topic, 
            true, 
            false, 
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
            ), Times.Once);
    }

    [Fact]
    public void Dispose_ShouldDisposeConnection()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        var connection = context.Connection; //ensures a connection was made
        
        //Act
        context.Dispose();
        
        //Assert
        _connection.Verify(x => x.Dispose(), Times.Once);
    }

    [Fact]
    public async Task DisposeAsync_ShouldDisposeAsyncConnection()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        var connection = context.Connection; //ensures a connection was made
        
        //Act
        await context.DisposeAsync();
        
        //Assert
        _connection.Verify(x => x.DisposeAsync(), Times.Once);
    }

    [Fact]
    public async Task DisposeAsync_WithoutConnectionShouldReturn()
    {
        //Arrange
        var context = new NijntjeContext(_options.Object);
        
        //Act
        await context.DisposeAsync();
        
        //Assert
        _connection.Verify(x => x.DisposeAsync(), Times.Never);
    }
}