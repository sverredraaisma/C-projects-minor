using Nijntje.Core.Models;

namespace Nijntje.Core.Test.Models;

public class DomainEventTest
{
    [Fact]
    public void DomainEvent_ShouldConstruct_WithCurrentTimestamp()
    {
        //Arrange
        var preConstructTimestamp = DateTime.UtcNow;
        
        //Act
        var domainEvent = new DomainEvent(Guid.Empty);
        
        //Assert
        Assert.True(preConstructTimestamp < domainEvent.Timestamp);
        Assert.True(domainEvent.Timestamp < DateTime.UtcNow);
    }
}