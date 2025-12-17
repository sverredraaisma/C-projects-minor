using Nijntje.Events;

namespace Nijntje.Test.Events;

[TestClass]
public class DomainEvents_test
{
    [TestMethod]
    public void DomainEvent_ShouldSetCorrelationId()
    {
        // Arrange
        var correlationId = new Guid("d8b4bdd9-1f8b-4623-b1e4-fde53ff66182");
        
        // Act
        var sut = new DomainEvent(correlationId);
        
        // Assert
        Assert.AreEqual(correlationId, sut.CorrelationId);
    }

    [TestMethod]
    public void DomainEvent_ShouldSetTimeStamp()
    {
        // Arrange
        var correlationId = new Guid("d8b4bdd9-1f8b-4623-b1e4-fde53ff66182");
        var time = DateTime.UtcNow;
        
        // Act
        var sut = new DomainEvent(correlationId);
        
        // Assert
        TimeSpan difference = sut.Timestamp - time;
        Assert.IsTrue(difference.TotalMilliseconds < 1000);
    }

}