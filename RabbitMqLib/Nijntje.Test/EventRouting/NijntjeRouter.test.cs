using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Nijntje.Config;
using Nijntje.EventRouting;
using Nijntje.Events;

namespace Nijntje.Test.EventRouting;

[TestClass]
[DoNotParallelize]
public class NijntjeRouter_test
{
    [TestCleanup]
    public void Cleanup()
    {
        Log.Services = null;
    }
    
    [TestMethod]
    public void Constructor_ShouldNotSetTopics_WhenNoHandlersAreGiver()
    {
        // Arrange + Act
        NijntjeRouter sut = new NijntjeRouter([]);
        
        // Assert
        Assert.IsFalse(sut.Topics.Any());
    }
    
    [TestMethod]
    public void Constructor_ShouldSetOneTopic_WhenOneHandlerIsGiver()
    {
        // Arrange + Act
        Mock<IHandlerInvoker> mockHandler = new Mock<IHandlerInvoker>();
        mockHandler.Setup(handler => handler.Topic).Returns("Topic");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        
        // Assert
        Assert.AreEqual(1, sut.Topics.Count());
        Assert.AreEqual("Topic", sut.Topics.First());
    }
    
    [TestMethod]
    public void Constructor_ShouldSetOneTopic_WhenMultipleHandlerIsGiver()
    {
        // Arrang
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();
        
        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic2");
        mockHandler3.Setup(handler => handler.Topic).Returns("Topic3");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object,  mockHandler2.Object, mockHandler3.Object };
        
        // Act
        NijntjeRouter sut = new NijntjeRouter(handlers);
        
        // Assert
        Assert.AreEqual(3, sut.Topics.Count());
        Assert.IsTrue(sut.Topics.Contains("Topic1"));
        Assert.IsTrue(sut.Topics.Contains("Topic2"));
        Assert.IsTrue(sut.Topics.Contains("Topic3"));
    }

    [TestMethod]
    public void Route_ShouldSendMessageToCorrectHandler()
    {
        // Arrang
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic2");
        mockHandler3.Setup(handler => handler.Topic).Returns("Topic3");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object, mockHandler2.Object, mockHandler3.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        // Act
        sut.Route(new EventMessage("Topic1", "message"));

        // Assert
        mockHandler1.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce());

        mockHandler2.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
        
        mockHandler3.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
    }
    
    [TestMethod]
    public void Route_ShouldSendMessageToCorrectHandler_WithMultipleCorrectHandlers()
    {
        // Arrang
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler3.Setup(handler => handler.Topic).Returns("Topic3");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object, mockHandler2.Object, mockHandler3.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        // Act
        sut.Route(new EventMessage("Topic1", "message"));

        // Assert
        mockHandler1.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce());

        mockHandler2.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce);
        
        mockHandler3.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
    }
    
    [TestMethod]
    public void Route_ShouldSendMessageToCatchAllWhenNoHandlersFound()
    {
        // Arrang
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic2");
        mockHandler3.Setup(handler => handler.Topic).Returns("#");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object, mockHandler2.Object, mockHandler3.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        // Act
        sut.Route(new EventMessage("Topic3", "message"));

        // Assert
        mockHandler1.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);

        mockHandler2.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
        
        mockHandler3.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce);
    }
    
    [TestMethod]
    public void Route_ShouldNotSendMessageToCatchAllWhenHandlerFound()
    {
        // Arrang
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic2");
        mockHandler3.Setup(handler => handler.Topic).Returns("#");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object, mockHandler2.Object, mockHandler3.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        // Act
        sut.Route(new EventMessage("Topic1", "message"));

        // Assert
        mockHandler1.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce());

        mockHandler2.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
        
        mockHandler3.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
    }
    
    [TestMethod]
    public void Route_ShouldLogWhenDispatchingMessage()
    {
        // Arrang
        var logger = new Mock<ILogger<NijntjeRouter>>();
        Log.Services = new ServiceCollection()
            .AddSingleton(logger.Object)
            .BuildServiceProvider();
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler2 = new Mock<IHandlerInvoker>();
        Mock<IHandlerInvoker> mockHandler3 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler2.Setup(handler => handler.Topic).Returns("Topic1");
        mockHandler3.Setup(handler => handler.Topic).Returns("#");
        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object, mockHandler2.Object, mockHandler3.Object };
        NijntjeRouter sut = new NijntjeRouter(handlers);
        // Act
        sut.Route(new EventMessage("Topic1", "message"));

        // Assert
        mockHandler1.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce());

        mockHandler2.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.AtLeastOnce);
        
        mockHandler3.Verify(
            handler => handler.Dispatch(It.IsAny<EventMessage>()),
            Times.Never);
        
        logger.Verify(
            x => x.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()
                    .Contains("Dispatching event with topic Topic1 to handler with topic Topic1")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.Exactly(2));
    }
    
    [TestMethod]
    public void Route_ShouldLogHandlerRegistration()
    {
        // Arrang
        var logger = new Mock<ILogger<NijntjeRouter>>();
        Log.Services = new ServiceCollection()
            .AddSingleton(logger.Object)
            .BuildServiceProvider();
        Mock<IHandlerInvoker> mockHandler1 = new Mock<IHandlerInvoker>();

        mockHandler1.Setup(handler => handler.Topic).Returns("Topic1");

        IEnumerable<IHandlerInvoker> handlers = new[] { mockHandler1.Object};
        // Act
        
        NijntjeRouter sut = new NijntjeRouter(handlers);
        
        // Assert
        logger.Verify(
            x => x.Log(
                LogLevel.Debug,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString()
                    .Contains("NijntjeRouter has registered 1 handlers")),
                null,
                It.IsAny<Func<It.IsAnyType, Exception, string>>()),
            Times.AtLeastOnce);
    }
}
