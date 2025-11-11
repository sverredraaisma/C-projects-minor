using Core.Config;
using RabbitMQ.Client;

namespace Core.Test.Config;

public class NijntjeOptionsTest
{
    [Fact]
    public void NijntjeOptions_ShouldHaveLocalHostAsDefaultHostName()
    {
        //Act
        var options = new NijntjeOptions
        {
            ExchangeName = "MVM.Test.Exchange"
        };
        
        //Assert
        Assert.Equal("localhost", options.HostName);
    }

    [Fact]
    public void NijntjeOptions_ShouldHave5672AsDefaultPort()
    {
        //Act
        var options = new NijntjeOptions
        {
            ExchangeName = "MVM.Test.Exchange"
        };
        
        //Assert
        Assert.Equal(5672, options.Port);
    }

    [Fact]
    public void NijntjeOptions_ShouldHaveGuestAsDefaultUserName()
    {
        //Act
        var options = new NijntjeOptions
        {
            ExchangeName = "MVM.Test.Exchange"
        };
        
        //Assert
        Assert.Equal("guest", options.UserName);
    }

    [Fact]
    public void NijntjeOptions_ShouldHaveGuestAsDefaultPassword()
    {
        //Act
        var options = new NijntjeOptions
        {
            ExchangeName = "MVM.Test.Exchange"
        };
        
        //Assert
        Assert.Equal("guest", options.Password);
    }

    [Fact]
    public void CreateFactory_ShouldReturnAConnectionFactory()
    {
        //Arrange
        var options = new NijntjeOptions
        {
            HostName = "localhost",
            Port = 5672,
            UserName = "guest",
            Password = "guest",
            ExchangeName = "MVM.Test.Exchange"
        };
        
        //Act
        var factory = options.CreateFactory();
        
        //Assert
        Assert.IsAssignableFrom<IConnectionFactory>(factory);
    }
}