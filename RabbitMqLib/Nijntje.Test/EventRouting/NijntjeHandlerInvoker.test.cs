using System.Reflection;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Nijntje.EventRouting;
using Nijntje.Events;

namespace Nijntje.Test.EventRouting;

[TestClass]
[DoNotParallelize]
public class NijntjeHandlerInvoker_test
{
    public class TestEvent : DomainEvent
    {
        public string Name { get; set; }

        public TestEvent(Guid correlationId) : base(correlationId)
        {
        }
    }

    public class TestListener
    {
        public bool WasCalled { get; private set; }
        public TestEvent? ReceivedEvent { get; private set; }

        public virtual void Handle(TestEvent evt)
        {
            WasCalled = true;
            ReceivedEvent = evt;
        }
    }

    [TestMethod]
    public void Dispatch_ShouldInvokeHandlerWithDeserializedEvent()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddTransient<TestListener>();
        var provider = services.BuildServiceProvider();

        var handlerMethod = typeof(TestListener).GetMethod(nameof(TestListener.Handle));
        var invoker = new HandlerInvoker(
            typeof(TestListener),
            topic: "test-topic",
            handlerMethod: handlerMethod!,
            parameterType: typeof(TestEvent),
            serviceProvider: provider
        );

        var originalEvent = new TestEvent(Guid.NewGuid()) { Name = "UnitTest" };
        var serialized = JsonSerializer.Serialize(originalEvent);
        var message = new EventMessage("test-topic", serialized);

        // Act
        invoker.Dispatch(message);

        // Assert
        var listener = ActivatorUtilities.CreateInstance<TestListener>(provider);
        Assert.AreEqual("test-topic", invoker.Topic);
    }

    [TestMethod]
    public void Dispatch_ShouldCallHandler_OnProvidedListenerType()
    {
        var listenerMock = new Mock<TestListener>() { CallBase = true };

        var services = new ServiceCollection();
        services.AddTransient(typeof(TestListener), _ => listenerMock.Object);
        var provider = services.BuildServiceProvider();

        var handlerMethod = typeof(TestListener).GetMethod(nameof(TestListener.Handle))!;
        var invoker = new HandlerInvoker(
            typeof(TestListener),
            "topic",
            handlerMethod,
            typeof(TestEvent),
            provider
        );

        var testEvent = new TestEvent(Guid.NewGuid()) { Name = "Mocked" };
        var message = new EventMessage("topic", JsonSerializer.Serialize(testEvent));

        // Act
        invoker.Dispatch(message);

        // Assert
        listenerMock.Verify(l => l.Handle(It.Is<TestEvent>(e => e.Name == "Mocked")), Times.Once);
    }
}