using Moq;
using Nijntje.Config;
using Nijntje.Events;
using Nijntje.Services;

namespace Nijntje.Test.Services;

[TestClass]
public class NijntjeHostedService_test
{
    [TestMethod]
    public void StartAsync_ShouldCallSetupQueueAsync()
    {
        // Arrange
        var routerMock = new Mock<INijntjeRouter>();
        var receiverMock = new Mock<IBasicReceiver>();
        var cancellationToken = new CancellationToken();
        var sut = new NijntjeHostedService(receiverMock.Object, routerMock.Object);
        
        // Act
        sut.StartAsync(cancellationToken).Wait();
        
        // Assert
        receiverMock.Verify(
            receiver => receiver.SetupQueueAsync(It.IsAny<IEnumerable<string>>()),
            Times.AtLeastOnce());
    }

    [TestMethod]
    public void StartAsync_ShouldCallStartReceivingAsync()
    {
        // Arrange
        var routerMock = new Mock<INijntjeRouter>();
        var receiverMock = new Mock<IBasicReceiver>();
        var cancellationToken = new CancellationToken();
        var sut = new NijntjeHostedService(receiverMock.Object, routerMock.Object);
        
        // Act
        sut.StartAsync(cancellationToken).Wait();
        
        // Assert
        receiverMock.Verify(
            receiver => receiver.StartReceivingAsync(It.IsAny<Action<EventMessage>>()),
            Times.AtLeastOnce());
    }
    
    [TestMethod]
    public void StopAsync_ShouldCallDispose()
    {
        // Arrange
        var routerMock = new Mock<INijntjeRouter>();
        var receiverMock = new Mock<IBasicReceiver>();
        var cancellationToken = new CancellationToken();
        var sut = new NijntjeHostedService(receiverMock.Object, routerMock.Object);
        
        // Act
        sut.StopAsync(cancellationToken).Wait();
        
        // Assert
        receiverMock.Verify(
            receiver => receiver.Dispose(),
            Times.AtLeastOnce());
    }
}