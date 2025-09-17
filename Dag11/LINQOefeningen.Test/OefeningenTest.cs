namespace LINQOefeningen.Test;

public class OefeningenTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(1, "Sverre")]
    [InlineData(2, "Sverre", "Stefan")]
    [InlineData(2, "Sverre", "Stefan", "Sverre")]
    public void AantalVerschillendeNamen_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefeningen.AantalVerschillendeNamen([..namen]);

        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(0, "Sverre")]
    [InlineData(1, "Stefan")]
    [InlineData(2, "Aiden", "Stefan")]
    public void AantalNamenMetLetterMethod_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefeningen.AantalNamenMetLetterMethod([..namen], "a");

        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0, "a")]
    [InlineData(0, "a", "Sverre")]
    [InlineData(1, "a", "Stefan")]
    [InlineData(2, "a", "Aiden", "Stefan")]
    public void AantalNamenMetLetterComprehension_GivesCorrectResult(int expectedResult, string letter, params string[] namen)
    {
        var result = Oefeningen.AantalNamenMetLetterComprehension([..namen], letter);

        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName()
    {
        List<string> namen = ["Aiden"];
        List<char> expectedResult = ['A'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterMethod(namen, "a");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName()
    {
        List<string> namen = ["Aiden"];
        List<char> expectedResult = ['A'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterComprehension(namen, "a");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName_WithLetter()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterMethod(namen, "v");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName_WithLetter()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterComprehension(namen, "v");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName_WithLetterInCorrectOrder()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S', 'A'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterMethod(namen, "e");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName_WithLetterInCorrectOrder()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S', 'A'];
        
        var result = Oefeningen.EersteLettersNaamMetLetterComprehension(namen, "e");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(6, "Sverre")]
    [InlineData(5, "Sverre", "Steef")]
    [InlineData(12, "Sverre", "Stefan")]
    public void SomLengtesKortsteNamenMethod_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefeningen.SomLengtesKortsteNamenMethod([..namen]);
        
        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(6, "Sverre")]
    [InlineData(5, "Sverre", "Steef")]
    [InlineData(12, "Sverre", "Stefan")]
    public void SomLengtesKortsteNamenComprehension_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefeningen.SomLengtesKortsteNamenComprehension([..namen]);
        
        Assert.Equal(expectedResult, result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesNothingOnEmptyList()
    {
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteMethod([]);
        
        Assert.Empty(result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesOnlyNameOnListWithOneName()
    {
        List<string> namen = ["Sverre"];
        List<string> expectedResult = ["Sverre"];
        
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteMethod(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesNamesWithMostCommonLength()
    {
        List<string> namen = ["Sverre", "Stefan", "Erwin"];
        List<string> expectedResult = ["Sverre", "Stefan"];
        
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteMethod(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesNothingOnEmptyList()
    {
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteComprehension([]);
        
        Assert.Empty(result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesOnlyNameOnListWithOneName()
    {
        List<string> namen = ["Sverre"];
        List<string> expectedResult = ["Sverre"];
        
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteComprehension(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesNamesWithMostCommonLength()
    {
        List<string> namen = ["Sverre", "Stefan", "Erwin"];
        List<string> expectedResult = ["Sverre", "Stefan"];
        
        var result = Oefeningen.AlleNamenMetDeMeestVoorkomendeLengteComprehension(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
}