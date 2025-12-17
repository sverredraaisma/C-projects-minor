using Nijntje.Builder;

namespace Nijntje.Test.Builder.TypeFinder;
[TestClass]
public class HandlerAttribute_test
{
    [TestMethod]
    public void HandlerAttribute_ShouldSetTopicOnCreation()
    {
        // Arrange
        var sut = new HandlerAttribute("test-topic");
        
        // Act
        var result = sut.Topic;        
        
        // Assert
        Assert.AreEqual("test-topic", result);
    }
}