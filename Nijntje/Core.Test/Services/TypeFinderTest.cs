using Core.Attributes;
using Core.Services;

namespace Core.Test.Services;

public class TypeFinderTest
{
    [Fact]
    public void TypeFinder_ShouldIncludeThisClass()
    {
        //Arrange
        var sut = new TypeFinder();
        
        //Act
        var types = sut.FindAllTypes();
        
        //Assert
        Assert.Contains(types, type => type == typeof(TypeFinderTest));
    }
}