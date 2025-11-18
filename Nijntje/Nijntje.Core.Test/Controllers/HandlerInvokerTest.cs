using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Nijntje.Core.Controllers;
using Nijntje.Core.Models;

namespace Nijntje.Core.Test.Controllers;

public class HandlerInvokerTest
{
    [Fact]
    public void Dispatch_ShouldInvokeMethodWithSerializedBody()
    {
        //Arrange
        var services = new ServiceCollection();
        
        var helperMock = new Mock<IInvokerTestHelper>();
        services.AddSingleton(helperMock.Object);
        
        var serviceProvider = services.BuildServiceProvider();
        
        var sut = new HandlerInvoker(
            typeof(IInvokerTestHelper),
            "topic",
            typeof(IInvokerTestHelper).GetMethods().First(),
            typeof(InvokerTestHelperEvent),
            serviceProvider);

        var eventMessage =
            new EventMessage("topic", JsonSerializer.Serialize(new InvokerTestHelperEvent { Message = "testMessage" }));

        //Act
        sut.Dispatch(eventMessage);
        
        //Assert
        helperMock.Verify(m =>
            m.MethodToCall(
                It.Is<InvokerTestHelperEvent>(mc => mc.Message == "testMessage")
            ));
    }
}

internal interface IInvokerTestHelper
{
    public void MethodToCall(InvokerTestHelperEvent message);
}

internal class InvokerTestHelperEvent
{
    public string Message { get; set; } = "";
}