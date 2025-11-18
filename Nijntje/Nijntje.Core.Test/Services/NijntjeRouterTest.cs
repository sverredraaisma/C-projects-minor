using Moq;
using Nijntje.Core.Controllers;
using Nijntje.Core.Models;
using Nijntje.Core.Services;

namespace Nijntje.Core.Test.Services;

public class NijntjeRouterTest
{
    [Fact]
    public void Topics_ShouldReturnTopicsOfHandlers()
    {
        //Arrange
        var handler1 = new Mock<IHandlerInvoker>();
        var handler2 = new Mock<IHandlerInvoker>();

        handler1.Setup(h => h.Topic).Returns("topic1");
        handler2.Setup(h => h.Topic).Returns("topic2");
        
        List<IHandlerInvoker> handlers =
        [
            handler1.Object,
            handler2.Object
        ];
        var sut = new NijntjeRouter(handlers);

        //Act
        var topics = sut.Topics.ToList();
        
        //Assert
        Assert.Contains("topic1", topics);
        Assert.Contains("topic2", topics);
    }
    
    
    [Fact]
    public void Route_ShouldOnlyRouteToHandlersWithSameTopic()
    {
        //Arrange
        var handler1 = new Mock<IHandlerInvoker>();
        var handler2 = new Mock<IHandlerInvoker>();
        var handler3 = new Mock<IHandlerInvoker>();

        handler1.Setup(h => h.Topic).Returns("topic1");
        handler2.Setup(h => h.Topic).Returns("topic2");
        handler3.Setup(h => h.Topic).Returns("topic1");
        
        List<IHandlerInvoker> handlers =
        [
            handler1.Object,
            handler2.Object,
            handler3.Object
        ];
        var sut = new NijntjeRouter(handlers);
        var eventMessage = new EventMessage("topic1", "body");

        //Act
        sut.Route(eventMessage);
        
        //Assert
        handler1.Verify(x => x.Dispatch(eventMessage), Times.Once);
        handler2.Verify(x => x.Dispatch(eventMessage), Times.Never);
        handler3.Verify(x => x.Dispatch(eventMessage), Times.Once);
    }
}