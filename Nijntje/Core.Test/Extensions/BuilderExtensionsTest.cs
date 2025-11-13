using Core.Config;
using Core.Controllers;
using Core.Extensions;
using Core.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;

namespace Core.Test.Extensions;

public class BuilderExtensionsTest
{
    [Fact]
    public void AddNijntje_ShouldAddNijntjeDependencies()
    {
        //Arrange
        var mockBuilder = new Mock<IHostBuilder>();
        var mockOptions = new Mock<NijntjeOptions>();
        var mockServices = new Mock<IServiceCollection>();

        mockBuilder
            .Setup(x => x.ConfigureServices(
                It.IsAny<Action<HostBuilderContext, IServiceCollection>>()
            )).Callback<Action<HostBuilderContext, IServiceCollection>>(action =>
                action.Invoke(new HostBuilderContext(new Dictionary<object, object>()), mockServices.Object)
            );
        
        //Act
        mockBuilder.Object.AddNijntje(mockOptions.Object);
        
        //Assert
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Singleton && 
                sd.ServiceType == typeof(INijntjeOptions) &&
                sd.ImplementationInstance == mockOptions.Object)
            ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Singleton && 
                sd.ServiceType == typeof(INijntjeContext) &&
                sd.ImplementationType == typeof(NijntjeContext))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(IBasicSender) &&
                sd.ImplementationType == typeof(BasicSender))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(IBasicReceiver) &&
                sd.ImplementationType == typeof(BasicReceiver))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Singleton && 
                sd.ServiceType == typeof(IHostedService) &&
                sd.ImplementationType == typeof(NijntjeHostedService))
        ), Times.Once);
    }
}