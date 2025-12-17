using Nijntje.Config;
using RabbitMQ.Client;

namespace Nijntje.Test.Config;

[TestClass]
public class NijntjeOptions_test
{
    [TestMethod]
    public void NijntjeOptions_WhenNoValuesAreSet_ShouldCreateOptionWithDefaultValues()
    {
        //Arrange
        var defaultHostName = "localhost";
        var defaultPort = 5672;
        var defaultUserName = "guest";
        var defaultPassword = "guest";
        
        //Act
        var result = new NijntjeOptions();

        //Assert
        Assert.AreEqual(defaultHostName, result.HostName);
        Assert.AreEqual(defaultPort, result.Port); 
        Assert.AreEqual(defaultUserName, result.UserName);
        Assert.AreEqual(defaultPassword, result.Password);
    }
    
    [TestMethod]
    public void NijntjeOptions_WhenNoValuesAreSet_ShouldNotSetExchangeNameOrQueueName()
    {
        //Act
        var result = new NijntjeOptions();

        //Assert
        Assert.IsNull(result.ExchangeName);
        Assert.IsNull(result.QueueName);
    }
    
    [TestMethod]
    public void NijntjeOptions_DefaultAreOverwritten_ShouldCreateOptionWithSetValues()
    {
        //Arrange
        var newHostName = "0.0.0.0";
        var newPort = 30000;
        var newUserName = "adminUser";
        var newPassword = "adminPassword";
        
        //Act
        var result = new NijntjeOptions()
        {
            HostName = newHostName,
            Port = newPort,
            UserName = newUserName,
            Password = newPassword
        };

        //Assert
        Assert.AreEqual(newHostName, result.HostName);
        Assert.AreEqual(newPort, result.Port); 
        Assert.AreEqual(newUserName, result.UserName);
        Assert.AreEqual(newPassword, result.Password);
    }
    
    [TestMethod]
    public void NijntjeOptions_WithQueue_ShouldSetQueueName()
    {
        //Arrange
        var newQueueName = "NewQueueName";
        
        //Act
        var result = new NijntjeOptions()
        {
            QueueName = newQueueName,
        };

        //Assert
        Assert.AreEqual(newQueueName, result.QueueName);
        Assert.IsNull(result.ExchangeName);
    }
    
    [TestMethod]
    public void NijntjeOptions_WithQueue_ShouldSetQExchangeName()
    {
        //Arrange
        var newExchangeName = "NewExchangeName";
        
        //Act
        var result = new NijntjeOptions()
        {
            ExchangeName = newExchangeName,
        };

        //Assert
        Assert.AreEqual(newExchangeName, result.ExchangeName);
        Assert.IsNull(result.QueueName);
    }
    
    [TestMethod]
    public void NijntjeOptions_WithQueueAndExchange_ShouldSetQueueAndExchangeName()
    {
        //Arrange
        var newExchangeName = "NewExchangeName";
        var newQueueName = "NewQueueName";
        //Act
        var result = new NijntjeOptions()
        {
            QueueName = newQueueName,
            ExchangeName = newExchangeName,
        };

        //Assert
        Assert.AreEqual(newExchangeName, result.ExchangeName);
        Assert.AreEqual(newQueueName, result.QueueName);
    }
    
    [TestMethod]
    public void NijntjeOptions_AllValuesAreSet_ShouldCreateOptionWithSetValues()
    {
        //Arrange
        var newHostName = "0.0.0.0";
        var newPort = 30000;
        var newUserName = "adminUser";
        var newPassword = "adminPassword";
        var newExchangeName = "NewExchangeName";
        var newQueueName = "NewQueueName";
        //Act
        var result = new NijntjeOptions()
        {
            QueueName = newQueueName,
            ExchangeName = newExchangeName,
            HostName = newHostName,
            Port = newPort,
            UserName = newUserName,
            Password = newPassword
        };

        //Assert
        Assert.AreEqual(newHostName, result.HostName);
        Assert.AreEqual(newPort, result.Port); 
        Assert.AreEqual(newUserName, result.UserName);
        Assert.AreEqual(newPassword, result.Password);
        Assert.AreEqual(newExchangeName, result.ExchangeName);
        Assert.AreEqual(newQueueName, result.QueueName);
    }
    
    [TestMethod]
    public void CreateFactory_WihtDefaultValues_ShouldReturnDefaultConfiguredConnectionFactory()
    {
        // Arrange
        var sut = new NijntjeOptions();

        // Act
        var factory = (ConnectionFactory) sut.CreateFactory();

        // Assert
        Assert.AreEqual("localhost", factory.HostName);
        Assert.AreEqual(5672, factory.Port);
        Assert.AreEqual("guest", factory.UserName);
        Assert.AreEqual("guest", factory.Password);
    }
    
    [TestMethod]
    public void CreateFactory_WithCustomValues_ShouldReturnConfiguredConnectionFactory()
    {
        // Arrange
        //Arrange
        var newHostName = "0.0.0.0";
        var newPort = 30000;
        var newUserName = "adminUser";
        var newPassword = "adminPassword";
        
        //Act
        var sut = new NijntjeOptions()
        {
            HostName = newHostName,
            Port = newPort,
            UserName = newUserName,
            Password = newPassword
        };

        // Act
        var factory = (ConnectionFactory) sut.CreateFactory();

        // Assert
        Assert.AreEqual(newHostName, factory.HostName);
        Assert.AreEqual(newPort, factory.Port);
        Assert.AreEqual(newUserName, factory.UserName);
        Assert.AreEqual(newPassword, factory.Password);
    }

    [TestMethod]
    public void CreateFactory_ShouldReturnNewInstances()
    {
        // Arrange
        var sut = new NijntjeOptions();

        // Act
        var factory1 = sut.CreateFactory();
        var factory2 = sut.CreateFactory();
        
        // Assert
        Assert.AreNotSame(factory1, factory2);
    }
}