using System.Text;
using System.Text.RegularExpressions;
using Core.Config;
using Core.Controllers;
using Core.Exceptions;
using Core.Models;
using Microsoft.Extensions.Logging;
using Moq;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace Core.Test.Controllers;

public class BasicReceiverTest
{
    private readonly Mock<INijntjeContext> _context;
    private readonly Mock<IChannel> _channel;
    private readonly Mock<ILogger<BasicReceiver>> _logger;
    private AsyncEventingBasicConsumer? _capturedConsumer = null;

    public BasicReceiverTest()
    {
        _context = new Mock<INijntjeContext>();
        _channel = new Mock<IChannel>();
        _logger = new Mock<ILogger<BasicReceiver>>();
        
        _context
            .Setup(x => x.CreateChannel())
            .Returns(_channel.Object);

        _channel
            .Setup(x => x.QueueDeclareAsync(
                    It.IsAny<string>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    It.IsAny<IDictionary<string, object?>?>(),
                    It.IsAny<bool>(),
                    It.IsAny<bool>(),
                    It.IsAny<CancellationToken>()
                ))
            .ReturnsAsync(new QueueDeclareOk("queueName", 0, 0));
        
        _channel.Setup(x => x.BasicConsumeAsync(
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<IAsyncBasicConsumer>(),
            It.IsAny<CancellationToken>()
        )).Callback<
            string, 
            bool, 
            string, 
            bool, 
            bool, 
            IDictionary<string, object?>?, 
            IAsyncBasicConsumer, 
            CancellationToken
        >((_, _, _, _, _, _, consumer, _) =>
            _capturedConsumer = consumer as AsyncEventingBasicConsumer
        );
    }

    [Fact]
    public void BasicReceiver_ShouldCreateChannel_OnConstruct()
    {
        //Act
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        
        //Assert
        _context
            .Verify(x => x.CreateChannel(), Times.Once);
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldDeclarePersistantQueue()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        
        //Act
        await receiver.SetupQueueAsync([]);

        //Assert
        _channel.Verify(x => x.QueueDeclareAsync(
            It.IsAny<string>(),
            true,
            It.IsAny<bool>(),
            false,
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldDeclareNonExclusiveQueue()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        
        //Act
        await receiver.SetupQueueAsync([]);

        //Assert
        _channel.Verify(x => x.QueueDeclareAsync(
            It.IsAny<string>(),
            It.IsAny<bool>(),
            false,
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldDeclareQueue_WithNameOfContext()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        await receiver.SetupQueueAsync([]);

        //Assert
        _channel.Verify(x => x.QueueDeclareAsync(
            "testQueueName",
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
        ));
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldBindEveryTopicToTheQueue()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.ExchangeName).Returns("");
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        await receiver.SetupQueueAsync(["topicOne", "topicTwo"]);

        //Assert
        _channel.Verify(x => x.QueueBindAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            "topicOne",
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
        
        _channel.Verify(x => x.QueueBindAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            "topicTwo",
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldWriteWarningIfNoTopics()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        await receiver.SetupQueueAsync([]);

        //Assert
        _logger.Verify(x => x.Log(
                LogLevel.Warning,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((o, t) => new Regex("no topics").IsMatch(o.ToString())),
                It.IsAny<Exception?>(),
                (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
                ), Times.Once);
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldNotWriteWarningIfTopics()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        await receiver.SetupQueueAsync(["topic"]);

        //Assert
        _logger.Verify(x => x.Log(
            LogLevel.Warning,
            It.IsAny<EventId>(),
            It.Is<It.IsAnyType>((o, t) => new Regex("no topics").IsMatch(o.ToString())),
            It.IsAny<Exception?>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ), Times.Never);
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldThrowException_WhenCalledTwice()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        await receiver.SetupQueueAsync([]);
        var sut = async () => await receiver.SetupQueueAsync([]);
        
        //Assert
        var exception = await Assert.ThrowsAsync<NijntjeException>(sut);
        Assert.Contains("only be set up once", exception.Message);
    }

    [Fact]
    public async Task SetupQueueAsync_ShouldThrowException_WhenCalledTwiceAsync()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        var task = new Task<QueueDeclareOk>(
            () => new QueueDeclareOk("testQueueName", 0, 0));
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        _channel.Setup(x => x.QueueDeclareAsync(
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<CancellationToken>()
            )).Returns(task);
        var exceptionBeenThrown = false;
        
        //Act
        var sutTask1 = receiver.SetupQueueAsync([]);
        var sutTask2 = receiver.SetupQueueAsync([]);
        Thread.Sleep(10);
        task.Start();
        
        try
        {
            await sutTask1;
            await sutTask2;
        }
        catch (NijntjeException)
        {
            exceptionBeenThrown = true;
        }

        //Assert
        Assert.True(exceptionBeenThrown);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldThrowException_WhenQueueNotSetUp()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        
        //Act
        var sut = async () => await receiver.StartReceivingAsync(_ => { });

        //Assert
        var exception = await Assert.ThrowsAsync<NijntjeException>(sut);
        Assert.Contains("Queue has to be setup", exception.Message);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldThrowException_WhenCalledTwice()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        NijntjeException? exception = null;
        var task = new Task<string>(() => "string");
        await receiver.SetupQueueAsync(["testTopic"]);
        
        _channel.Setup(x => x.BasicConsumeAsync(
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<IAsyncBasicConsumer>(),
            It.IsAny<CancellationToken>()
        )).Returns(task);
        
        //Act
        var sutTask1 = receiver.StartReceivingAsync(_ => { });
        var sutTask2 = receiver.StartReceivingAsync(_ => { });
        Thread.Sleep(10);
        task.Start();
        
        try
        {
            await sutTask1;
            await sutTask2;
        }
        catch (NijntjeException e)
        {
            exception = e;
        }

        //Assert
        Assert.NotNull(exception);
        Assert.Contains("not allowed to start receiving multiple times", exception.Message);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldCreateAndBindConsumer()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);

        //Act
        await receiver.StartReceivingAsync(_ => { });
        
        //Assert
        _channel.Verify(x => x.BasicConsumeAsync(
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<string>(),
            It.IsAny<bool>(),
            It.IsAny<bool>(),
            It.IsAny<IDictionary<string, object?>?>(),
            It.IsAny<IAsyncBasicConsumer>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldCreateEventMessageFromReceivedEvent()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        EventMessage? capturedEvent = null;
        
        //Act
        await receiver.StartReceivingAsync(message => capturedEvent = message);

        await _capturedConsumer!.HandleBasicDeliverAsync(
            "ct",
            0,
            false,
            "ex",
            "testTopic",
            new BasicProperties(),
            Encoding.Unicode.GetBytes("bodyMessage")
        );

        //Assert
        Assert.NotNull(capturedEvent);
        Assert.Equal("bodyMessage", capturedEvent.Body);
        Assert.Equal("testTopic", capturedEvent.Topic);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldNotAckBeforeSyncFunctionCompletion()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        var task = new Task(() => { });
        var syncFunctionEnteredTask = new Task(() => { });
        await receiver.StartReceivingAsync(_ =>
        {
            syncFunctionEnteredTask.Start();
            task.Wait();
        });
        
        //Act
        var deliverTask = _capturedConsumer!.HandleBasicDeliverAsync(
            "ct",
            0,
            false,
            "ex",
            "testTopic",
            new BasicProperties(),
            Encoding.Unicode.GetBytes("bodyMessage")
        );

        await syncFunctionEnteredTask;
        
        //Assert
        _channel
            .Verify(x => x.BasicAckAsync(
                It.IsAny<ulong>(), 
                It.IsAny<bool>(), 
                It.IsAny<CancellationToken>()), Times.Never);
        
        //Cleanup
        task.Start();
        await deliverTask;
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldNotAckBeforeAsyncFunctionCompletion()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        var task = new Task(() => { });
        var asyncFunctionEnteredTask = new Task(() => { });
        await receiver.StartReceivingAsync(async _ =>
        {
            asyncFunctionEnteredTask.Start();
            await task;
        });
        
        //Act
        var deliverTask = _capturedConsumer!.HandleBasicDeliverAsync(
            "ct",
            0,
            false,
            "ex",
            "testTopic",
            new BasicProperties(),
            Encoding.Unicode.GetBytes("bodyMessage")
        );

        await asyncFunctionEnteredTask;
        
        //Assert
        _channel
            .Verify(x => x.BasicAckAsync(
                It.IsAny<ulong>(), 
                It.IsAny<bool>(), 
                It.IsAny<CancellationToken>()), Times.Never);
        
        //Cleanup
        task.Start();
        await deliverTask;
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldAckAfterSyncFunctionCompletion()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        await receiver.StartReceivingAsync(_ => { });
        
        //Act
        await _capturedConsumer!.HandleBasicDeliverAsync(
            "ct",
            123,
            false,
            "ex",
            "testTopic",
            new BasicProperties(),
            Encoding.Unicode.GetBytes("bodyMessage")
        );
        
        //Assert
        _channel
            .Verify(x => x.BasicAckAsync(
                123, 
                It.IsAny<bool>(), 
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldAckAfterAsyncFunctionCompletion()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        await receiver.StartReceivingAsync(async _ => await Task.CompletedTask);
        
        //Act
        await _capturedConsumer!.HandleBasicDeliverAsync(
            "ct",
            123,
            false,
            "ex",
            "testTopic",
            new BasicProperties(),
            Encoding.Unicode.GetBytes("bodyMessage")
        );
        
        //Assert
        _channel
            .Verify(x => x.BasicAckAsync(
                123, 
                It.IsAny<bool>(), 
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldNackAfterSyncFunctionThrowsException_AndRethrow()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        var exception = new Exception("");
        await receiver.StartReceivingAsync((Action<EventMessage>)(_ => throw exception));
        
        //Act
        var sut = async () => 
            await _capturedConsumer!.HandleBasicDeliverAsync(
                "ct",
                123,
                false,
                "ex",
                "testTopic",
                new BasicProperties(),
                Encoding.Unicode.GetBytes("bodyMessage")
            );
        
        //Assert
        var caughtException = await Assert.ThrowsAsync<Exception>(sut);
        Assert.Equal(exception, caughtException);
        
        _channel
            .Verify(x => x.BasicNackAsync(
                123, 
                It.IsAny<bool>(), 
                true,
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StartReceivingAsync_ShouldNackAfterAsyncFunctionThrowsException_AndRethrow()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        _context.Setup(x => x.QueueName).Returns("testQueueName");
        await receiver.SetupQueueAsync(["testTopic"]);
        var exception = new Exception("");
        await receiver.StartReceivingAsync(_ => throw exception);
        
        //Act
        var sut = async () => 
            await _capturedConsumer!.HandleBasicDeliverAsync(
                "ct",
                123,
                false,
                "ex",
                "testTopic",
                new BasicProperties(),
                Encoding.Unicode.GetBytes("bodyMessage")
            );
        
        //Assert
        var caughtException = await Assert.ThrowsAsync<Exception>(sut);
        Assert.Equal(exception, caughtException);
        
        _channel
            .Verify(x => x.BasicNackAsync(
                123, 
                It.IsAny<bool>(), 
                true,
                It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void Dispose_ShouldDisposeChannel()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        
        //Act
        receiver.Dispose();
        
        //Assert
        _channel.Verify(x => x.Dispose(), Times.Once);
    }

    [Fact]
    public async Task DisposeAsync_ShouldDisposeAsyncChannel()
    {
        //Arrange
        var receiver = new BasicReceiver(_context.Object, _logger.Object);
        
        //Act
        await receiver.DisposeAsync();
        
        //Assert
        _channel.Verify(x => x.DisposeAsync(), Times.Once);
    }

}