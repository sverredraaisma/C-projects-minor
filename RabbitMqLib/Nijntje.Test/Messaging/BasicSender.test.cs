using System.Text;
using Moq;
using Nijntje.Events;
using Nijntje.Test.Helpers;
using RabbitMQ.Client;

namespace Nijntje.Test.Messaging;

[TestClass]
public class BasicSender_test
{
    private Mock<IChannel> _channelMock;
    private Mock<INijntjeContext> _contextMock;
    
    public BasicSender_test()
    {
        _channelMock = new Mock<IChannel>();
        _contextMock = new Mock<INijntjeContext>();
        _contextMock.Setup(c => c.CreateChannel()).Returns(_channelMock.Object);
        _contextMock.Setup(c => c.ExchangeName).Returns("MVM.Exchange");
    }

    [TestMethod]
    public void Send_SendsCorrectUnicodeMessage()
    {
        // Arrange
        
        ReadOnlyMemory<byte> actualBody = ReadOnlyMemory<byte>.Empty;
        string actualTopic = "";
        string actualExchange = "";
        
        _channelMock.Setup(channel => channel.BasicPublishAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<BasicPropertyTypeMatcher>(), It.IsAny<ReadOnlyMemory<byte>>(), It.IsAny<CancellationToken>()))
            .Callback((string exchange, string topic, bool _, object _, ReadOnlyMemory<byte> body, CancellationToken _) =>
            {
                actualBody = body;
                actualTopic = topic;
                actualExchange = exchange;
            });
            
        string message = "Test message";
        string topic = "MVM.serviceName.EventName";
        
        using var sut = new BasicSender(_contextMock.Object);
        var eventMessage = new EventMessage(topic, message);

        // Act
        var result = sut.SendAsync(eventMessage);
        result.Wait();
        
        // Arrange
        Assert.AreNotEqual(ReadOnlyMemory<byte>.Empty, actualBody);
        ReadOnlyMemory<byte> expectedBody = Encoding.Unicode.GetBytes(message);
        CollectionAssert.AreEqual(expectedBody.ToArray(), actualBody.ToArray());
        Assert.AreEqual(topic, actualTopic);
        Assert.AreEqual("MVM.Exchange", actualExchange);
    }

    [TestMethod]
    public void Dispose_ShouldDisposeConnection_WhenCalled()
    {
        // Arrange
        using var sut = new BasicSender(_contextMock.Object);
    
        // Act
        sut.Dispose();

        // Assert
        _channelMock.Verify(c => c.Dispose(), Times.Once);
    }
    
    [TestMethod]
    public void Dispose_ShouldBeSafeToCallMultipleTimes()
    {
        // Arrange
        using var sut = new BasicSender(_contextMock.Object);
    
        // Act
        sut.Dispose();
        sut.Dispose();
        
        // Assert
        _channelMock.Verify(c => c.Dispose(), Times.Exactly(2));
    }
}