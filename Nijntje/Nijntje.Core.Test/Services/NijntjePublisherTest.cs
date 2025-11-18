using Moq;
using Nijntje.Core.Config;
using Nijntje.Core.Controllers;
using Nijntje.Core.Models;
using Nijntje.Core.Services;

namespace Nijntje.Core.Test.Services;

public class NijntjePublisherTest
{
    private Mock<IBasicSender> _sender = new();

    [Fact]
    public void NijntjePublisher_ShouldCreateBasicSender_WhenConstructedWithContext()
    {
        //Arrange
        var context = new Mock<INijntjeContext>();
        
        //Act
        var sut = new NijntjePublisher(context.Object);
        
        //Assert
        context.Verify(c => c.CreateChannel(), Times.Once);
    }

    [Fact]
    public async Task Publish_ShouldSendCorrectEventMessage()
    {
        //Arrange
        var objectToSend = new TestEvent(Guid.Empty);
        var topic = "messageTopic";
        var sut = new NijntjePublisher(_sender.Object);

        //Act
        await sut.Publish(topic, objectToSend);
        
        //Assert
        _sender.Verify(x =>
            x.SendAsync(
                It.Is<EventMessage>(em =>
                    em.Topic == topic &&
                    em.Body.Contains("\"PropertyName\":\"PropertyValue\"")
                )));
    }

    [Fact]
    public void Dispose_ShouldDisposeSender()
    {
        //Arrange
        var sut = new NijntjePublisher(_sender.Object);
        
        //Act
        sut.Dispose();
        
        //Assert
        _sender.Verify(x => x.Dispose(), Times.Once);
    }
    
    [Fact]
    public async Task DisposeAsync_ShouldDisposeAsyncSender()
    {
        //Arrange
        var sut = new NijntjePublisher(_sender.Object);
        
        //Act
        await sut.DisposeAsync();
        
        //Assert
        _sender.Verify(x => x.DisposeAsync(), Times.Once);
    }
}

file class TestEvent(Guid guid) : DomainEvent(guid)
{
    public string PropertyName { get; set; } = "PropertyValue";
}