using Moq;
using Nijntje.Core.Controllers;
using Nijntje.Core.Services;

namespace Nijntje.Core.Test.Services;

public class NijntjeHostedServiceTest
{
    private readonly Mock<IBasicReceiver> _receiver = new();
    private readonly Mock<INijntjeRouter> _router = new();

    [Fact]
    public async Task StartAsync_ShouldStartQueueWithRouterTopics()
    {
        //Arrange
        string[] topics = ["topic"];
        _router.Setup(x => x.Topics).Returns(topics);
        var sut = new NijntjeHostedService(_receiver.Object, _router.Object);
        
        //Act
        await sut.StartAsync(CancellationToken.None);
        
        //Assert
        _receiver.Verify(x => x.SetupQueueAsync(topics), Times.Once);
        _receiver.Verify(x => x.StartReceivingAsync(_router.Object.Route), Times.Once);
    }

    [Fact]
    public async Task StopAsync_ShouldDisposeReceiver()
    {
        //Arrange
        var sut = new NijntjeHostedService(_receiver.Object, _router.Object);
        
        //Act
        await sut.StopAsync(CancellationToken.None);
        
        //Assert
        _receiver.Verify(x => x.DisposeAsync(), Times.Once);
    }
}