using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Nijntje.Core.Builder;
using Nijntje.Core.Config;
using Nijntje.Core.Controllers;
using Nijntje.Core.Services;

namespace Nijntje.Core.Test.Builder;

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
                sd.ServiceType == typeof(IBasicReceiver) &&
                sd.ImplementationType == typeof(BasicReceiver))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Singleton && 
                sd.ServiceType == typeof(IHostedService) &&
                sd.ImplementationType == typeof(NijntjeHostedService))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(INijntjePublisher) &&
                sd.ImplementationType == typeof(NijntjePublisher))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(ITypeFinder) &&
                sd.ImplementationType == typeof(TypeFinder))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(IRuntimeBuilder) &&
                sd.ImplementationType == typeof(RuntimeBuilder))
        ), Times.Once);
        
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd => 
                sd.Lifetime == ServiceLifetime.Transient && 
                sd.ServiceType == typeof(INijntjeRouter) &&
                sd.ImplementationFactory != null)
        ), Times.Once);
    }
    
    [Fact]
    public void AddNijntje_ShouldAddEnvironmentVarsAsOptions_WhenEmptyConstructor()
    {
        //Arrange
        var mockBuilder = new Mock<IHostBuilder>();
        var mockServices = new Mock<IServiceCollection>();

        Environment.SetEnvironmentVariable("Nijntje_ExchangeName", "exchangeName");
        Environment.SetEnvironmentVariable("Nijntje_QueueName", "queueName");
        Environment.SetEnvironmentVariable("Nijntje_HostName", "hostName");
        Environment.SetEnvironmentVariable("Nijntje_Password", "password");
        Environment.SetEnvironmentVariable("Nijntje_UserName", "userName");
        Environment.SetEnvironmentVariable("Nijntje_port", "1234");
        
        mockBuilder
            .Setup(x => x.ConfigureServices(
                It.IsAny<Action<HostBuilderContext, IServiceCollection>>()
            )).Callback<Action<HostBuilderContext, IServiceCollection>>(action =>
                action.Invoke(new HostBuilderContext(new Dictionary<object, object>()), mockServices.Object)
            );
        
        //Act
        mockBuilder.Object.AddNijntje();
        
        //Assert
        mockServices.Verify(x => x.Add(
            It.Is<ServiceDescriptor>(sd =>
                    sd.ImplementationInstance != null &&
                    sd.ImplementationInstance.GetType() == typeof(NijntjeOptions) &&
                    (sd.ImplementationInstance as NijntjeOptions)!.HostName == "hostName" &&
                    (sd.ImplementationInstance as NijntjeOptions)!.ExchangeName == "exchangeName" &&
                    (sd.ImplementationInstance as NijntjeOptions)!.QueueName == "queueName" &&
                    (sd.ImplementationInstance as NijntjeOptions)!.Password == "password" &&
                    (sd.ImplementationInstance as NijntjeOptions)!.UserName == "userName" &&
                    (sd.ImplementationInstance as NijntjeOptions)!.Port == 1234 &&
                    sd.Lifetime == ServiceLifetime.Singleton &&
                    sd.ServiceType == typeof(INijntjeOptions) &&
                    sd.ImplementationInstance!.GetType() == typeof(NijntjeOptions))
            ), Times.Once);
    }
}