namespace Nijntje.Test.Builder;

using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Nijntje.Builder;
using Nijntje.Config;
using Nijntje.EventRouting;
using System.Linq;


[TestClass]
[DoNotParallelize]
public class RuntimeBuilder_test
{
    private Mock<ITypeFinder> _typeFinderMock;
    private Mock<IServiceProvider> _serviceProviderMock;

    [TestInitialize]
    public void Setup()
    {
        _typeFinderMock = new Mock<ITypeFinder>();
        _serviceProviderMock = new Mock<IServiceProvider>();
    }

    [EventListener]
    private class TestListener
    {
        [Handler("topic.a")]
        public void Handle(TestEvent e)
        {
        }

        public void NotAHandler(TestEvent e)
        {
        }
    }
    
    private class InheritedListener : TestListener
    {
        [Handler("topic.b")]
        public void Handle(TestEvent e)
        {
        }

    }

    private class TestEvent
    {
    }
    
    [TestMethod]
    public void RegisterEventListener_ShouldRegisterHandlers_ForAnnotatedMethods()
    {
        // Arrange
        var builder = new RuntimeBuilder(_typeFinderMock.Object, _serviceProviderMock.Object);

        // Act
        var router = builder.RegisterEventListener(typeof(TestListener)).Build();

        // Assert
        Assert.IsInstanceOfType(router, typeof(NijntjeRouter));

        var topics = ((NijntjeRouter)router).Topics.ToList();
        Assert.AreEqual(1, topics.Count);
        Assert.AreEqual("topic.a", topics[0]);
    }

    [TestMethod]
    public void DiscoverAndRegisterAllEventListeners_ShouldFindAndRegisterEventListeners()
    {
        // Arrange
        _typeFinderMock.Setup(tf => tf.FindAllTypes())
            .Returns(new[] { typeof(TestListener) });

        var builder = new RuntimeBuilder(_typeFinderMock.Object, _serviceProviderMock.Object);

        // Act
        var router = builder.DiscoverAndRegisterAllEventListeners().Build();

        // Assert
        Assert.IsInstanceOfType(router, typeof(NijntjeRouter));

        var topics = ((NijntjeRouter)router).Topics.ToList();
        Assert.AreEqual(1, topics.Count);
        Assert.AreEqual("topic.a", topics[0]);
    }

    [TestMethod]
    public void Build_ShouldReturnRouterWithAllRegisteredHandlers()
    {
        // Arrange
        var builder = new RuntimeBuilder(_typeFinderMock.Object, _serviceProviderMock.Object);

        // Act
        var router = builder.RegisterEventListener(typeof(TestListener)).Build();

        // Assert
        Assert.IsNotNull(router);
        var topics = ((NijntjeRouter)router).Topics;
        CollectionAssert.Contains(topics.ToList(), "topic.a");
    }

    [TestMethod]
    public void RegisterEventListener_ShouldIgnoreMethodsWithoutHandlerAttribute()
    {
        // Arrange
        var mockType = typeof(TestListener);
        var builder = new RuntimeBuilder(_typeFinderMock.Object, _serviceProviderMock.Object);

        // Act
        var router = builder.RegisterEventListener(mockType).Build();

        // Assert
        var topics = ((NijntjeRouter)router).Topics;
        Assert.IsFalse(topics.Contains("NotAHandler"));
    }
}
