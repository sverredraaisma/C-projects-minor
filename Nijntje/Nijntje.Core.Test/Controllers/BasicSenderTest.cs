using System.Text;
using Moq;
using Nijntje.Core.Config;
using Nijntje.Core.Controllers;
using Nijntje.Core.Models;
using RabbitMQ.Client;

namespace Nijntje.Core.Test.Controllers;

public class BasicSenderTest
{
    private readonly Mock<INijntjeContext> _context;
    private readonly Mock<IChannel> _channel;
    
    public BasicSenderTest()
    {
        _context = new Mock<INijntjeContext>();
        _channel = new Mock<IChannel>();
        
        _context
            .Setup(x => x.CreateChannel())
            .Returns(_channel.Object);
    }

    [Fact]
    public void BasicSender_ShouldCreateChannel_WhenConstructed()
    {
        //Act
        var sender = new BasicSender(_context.Object);
        
        //Assert
        _context.Verify(x => x.CreateChannel(), Times.Once);
    }

    [Fact]
    public async Task BasicSender_ShouldPublishMessage_WhenSendAsyncCalled()
    {
        //Arrange
        var sender = new BasicSender(_context.Object);
        
        //Act
        await sender.SendAsync(
            new EventMessage(
                "TestTopic",
                "TestBody"
            )
        );
        
        //Assert
        _channel.Verify(x => x.BasicPublishAsync(
            It.IsAny<string>(), 
            "TestTopic", 
            It.IsAny<bool>(),
            It.IsAny<BasicProperties>(),
            It.IsAny<ReadOnlyMemory<byte>>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task BasicSender_ShouldPublishMessage_WithBodyInUnicode()
    {
        //Arrange
        var sender = new BasicSender(_context.Object);
        
        //Act
        await sender.SendAsync(
            new EventMessage(
                "TestTopic",
                "TestBody"
            )
        );
        
        //Assert
        _channel.Verify(x => x.BasicPublishAsync(
            It.IsAny<string>(),
            It.IsAny<string>(), 
            It.IsAny<bool>(),
            It.IsAny<BasicProperties>(),
            It.Is<ReadOnlyMemory<byte>>(memory => memory.ToArray().SequenceEqual(Encoding.Unicode.GetBytes("TestBody"))),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task BasicSender_ShouldPublishMessage_WithContextExchangeName()
    {
        //Arrange
        _context.Setup(x => x.ExchangeName).Returns("TestExchange");
        var sender = new BasicSender(_context.Object);
        
        //Act
        await sender.SendAsync(
            new EventMessage(
                "TestTopic",
                "TestBody"
            )
        );
        
        //Assert
        _channel.Verify(x => x.BasicPublishAsync(
            "TestExchange", 
            It.IsAny<string>(), 
            It.IsAny<bool>(),
            It.IsAny<BasicProperties>(),
            It.IsAny<ReadOnlyMemory<byte>>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task BasicSender_ShouldPublishMessage_ThatIsNotManditory()
    {
        //Arrange
        _context.Setup(x => x.ExchangeName).Returns("TestExchange");
        var sender = new BasicSender(_context.Object);
        
        //Act
        await sender.SendAsync(
            new EventMessage(
                "TestTopic",
                "TestBody"
            )
        );
        
        //Assert
        _channel.Verify(x => x.BasicPublishAsync(
            It.IsAny<string>(), 
            It.IsAny<string>(), 
            false,
            It.IsAny<BasicProperties>(),
            It.IsAny<ReadOnlyMemory<byte>>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public void Dispose_ShouldDisposeChannel()
    {
        //Arrange
        var sender = new BasicSender(_context.Object);
        
        //Act
        sender.Dispose();
        
        //Assert
        _channel.Verify(x => x.Dispose(), Times.Once);
    }

    [Fact]
    public async Task DisposeAsync_ShouldDisposeAsyncChannel()
    {
        //Arrange
        var sender = new BasicSender(_context.Object);
        
        //Act
        await sender.DisposeAsync();
        
        //Assert
        _channel.Verify(x => x.DisposeAsync(), Times.Once);
    }
}