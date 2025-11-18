using Moq;
using Nijntje.Core.Attributes;
using Nijntje.Core.Builder;
using Nijntje.Core.Models;
using Nijntje.Core.Services;

namespace Nijntje.Core.Test.Builder;

public class RuntimeBuilderTest
{
    private Mock<ITypeFinder> _typeFinder = new();
    private Mock<IServiceProvider> _serviceProvider = new();

    [Fact]
    public void DiscoverAndRegisterAllEventListeners_ShouldGetTypesFromTypeFinder_AndRegistersOnlyEventListeners()
    {
        //Arrange
        _typeFinder.Setup(tf => tf.FindAllTypes()).Returns([
            typeof(TestEventListener1),
            typeof(TestNotEventListener),
            typeof(TestEventListener2)
        ]);
        var sut = new RuntimeBuilder(_typeFinder.Object, _serviceProvider.Object);
        
        //Act
        sut.DiscoverAndRegisterAllEventListeners();

        var resultRouter = sut.Build();

        //Assert
        Assert.Equivalent(new List<string>{"topic1", "topic2", "topic5"}, resultRouter.Topics);
    }

    [Fact]
    public void RegisterEventListener_ShouldNotRegisterMethodWithoutParameter()
    {
        var sut = new RuntimeBuilder(_typeFinder.Object, _serviceProvider.Object);
        
        //Act
        sut.RegisterEventListener(typeof(TestNotEventListener));

        var resultRouter = sut.Build();

        //Assert
        Assert.Equivalent(new List<string>{"topic3"}, resultRouter.Topics);
        Assert.DoesNotContain("topic4", resultRouter.Topics);
    }
}

[EventListener]
file class TestEventListener1
{
    [Handler("topic1")]
    public void Topic1Handler(DomainEvent dm)
    {
        
    }

    [Handler("topic2")]
    public void Topic2Handler(DomainEvent dm)
    {
        
    }
}

file class TestNotEventListener
{
    [Handler("topic3")]
    public void Topic3Handler(DomainEvent dm)
    {
        
    }
    
    [Handler("topic4")]
    public void Topic4Handler()
    {
        
    }
}

[EventListener]
file class TestEventListener2
{
    [Handler("topic5")]
    public void Topic5Handler(DomainEvent dm)
    {
        
    }
}

