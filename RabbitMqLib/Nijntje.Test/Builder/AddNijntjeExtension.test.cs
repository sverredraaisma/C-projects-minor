using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Moq;
using Nijntje.Builder;
using Nijntje.Config;
using Nijntje.EventRouting;
using Nijntje.Services;

namespace Nijntje.Test.Builder;

[TestClass]
public class AddNijntjeExtension_test
{
    [TestCleanup]
    public void Cleanup()
    {
        // Clean up any environment variables between tests
        Environment.SetEnvironmentVariable("Nijntje_ExchangeName", null);
        Environment.SetEnvironmentVariable("Nijntje_QueueName", null);
        Environment.SetEnvironmentVariable("Nijntje_HostName", null);
        Environment.SetEnvironmentVariable("Nijntje_Port", null);
        Environment.SetEnvironmentVariable("Nijntje_UserName", null);
        Environment.SetEnvironmentVariable("Nijntje_Password", null);
    }

    [TestMethod]
    public void AddNijntje_UsesDefaultEnvironmentVariables_WhenNotSet()
    {
        // Arrange
        var builder = Host.CreateDefaultBuilder();

        // Act
        builder.AddNijntje();
        var host = builder.Build();
        var options = host.Services.GetRequiredService<INijntjeOptions>();

        // Assert
        Assert.AreEqual("MVM.DefaultExchange", options.ExchangeName);
        Assert.AreEqual("MVM.DefaultQueue", options.QueueName);
        Assert.AreEqual("localhost", options.HostName);
        Assert.AreEqual(5672, options.Port);
        Assert.AreEqual("admin", options.UserName);
        Assert.AreEqual("admin", options.Password);
    }

    [TestMethod]
    public void AddNijntje_UsesEnvironmentVariables_WhenProvided()
    {
        // Arrange
        Environment.SetEnvironmentVariable("Nijntje_ExchangeName", "CustomExchange");
        Environment.SetEnvironmentVariable("Nijntje_QueueName", "CustomQueue");
        Environment.SetEnvironmentVariable("Nijntje_HostName", "customhost");
        Environment.SetEnvironmentVariable("Nijntje_Port", "9999");
        Environment.SetEnvironmentVariable("Nijntje_UserName", "userX");
        Environment.SetEnvironmentVariable("Nijntje_Password", "passX");

        var builder = Host.CreateDefaultBuilder();

        // Act
        builder.AddNijntje();
        var host = builder.Build();
        var options = host.Services.GetRequiredService<INijntjeOptions>();

        // Assert
        Assert.AreEqual("CustomExchange", options.ExchangeName);
        Assert.AreEqual("CustomQueue", options.QueueName);
        Assert.AreEqual("customhost", options.HostName);
        Assert.AreEqual(9999, options.Port);
        Assert.AreEqual("userX", options.UserName);
        Assert.AreEqual("passX", options.Password);
    }

    [TestMethod]
    public void AddNijntje_RegistersAllCoreServices()
    {
        var builderMock = new Mock<IHostBuilder>();
        var mockOptions = new Mock<INijntjeOptions>();
        
        ServiceCollection capturedServices = null;

        builderMock
            .Setup(b => b.ConfigureServices(It.IsAny<Action<HostBuilderContext, IServiceCollection>>()))
            .Callback<Action<HostBuilderContext, IServiceCollection>>(config =>
            {
                var services = new ServiceCollection();
                config.Invoke(null, services);
                capturedServices = services;
            })
            .Returns(builderMock.Object);

        AddNijntjeExtension.AddNijntje(builderMock.Object, mockOptions.Object);

        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(INijntjeContext)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(IBasicSender)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(IBasicReceiver)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(INijntjePublisher)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(ITypeFinder)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(INijntjeRouter)));
        Assert.IsTrue(capturedServices.Any(d => d.ServiceType == typeof(IRuntimeBuilder)));
    }
}

