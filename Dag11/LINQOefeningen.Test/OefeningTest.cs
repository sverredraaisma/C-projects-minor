namespace LINQOefeningen.Test;

public class OefeningTest
{
    [Theory]
    [InlineData(0)]
    [InlineData(1, "Sverre")]
    [InlineData(2, "Sverre", "Stefan")]
    [InlineData(2, "Sverre", "Stefan", "Sverre")]
    public void AantalVerschillendeNamen_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefening.AantalVerschillendeNamen([..namen]);

        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(0, "Sverre")]
    [InlineData(1, "Stefan")]
    [InlineData(2, "Aiden", "Stefan")]
    public void AantalNamenMetLetterMethod_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefening.AantalNamenMetLetterMethod([..namen], "a");

        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0, "a")]
    [InlineData(0, "a", "Sverre")]
    [InlineData(1, "a", "Stefan")]
    [InlineData(2, "a", "Aiden", "Stefan")]
    public void AantalNamenMetLetterComprehension_GivesCorrectResult(int expectedResult, string letter, params string[] namen)
    {
        var result = Oefening.AantalNamenMetLetterComprehension([..namen], letter);

        Assert.Equal(expectedResult, result);
    }

    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName()
    {
        List<string> namen = ["Aiden"];
        List<char> expectedResult = ['A'];
        
        var result = Oefening.EersteLettersNaamMetLetterMethod(namen, "a");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName()
    {
        List<string> namen = ["Aiden"];
        List<char> expectedResult = ['A'];
        
        var result = Oefening.EersteLettersNaamMetLetterComprehension(namen, "a");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName_WithLetter()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S'];
        
        var result = Oefening.EersteLettersNaamMetLetterMethod(namen, "v");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName_WithLetter()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S'];
        
        var result = Oefening.EersteLettersNaamMetLetterComprehension(namen, "v");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterMethod_GivesFirstLettersOfName_WithLetterInCorrectOrder()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S', 'A'];
        
        var result = Oefening.EersteLettersNaamMetLetterMethod(namen, "e");
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void EersteLettersNaamMetLetterComprehension_GivesFirstLettersOfName_WithLetterInCorrectOrder()
    {
        List<string> namen = ["Aiden", "Sverre"];
        List<char> expectedResult = ['S', 'A'];
        
        var result = Oefening.EersteLettersNaamMetLetterComprehension(namen, "e");
        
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
        var result = Oefening.SomLengtesKortsteNamenMethod([..namen]);
        
        Assert.Equal(expectedResult, result);
    }
    
    [Theory]
    [InlineData(0)]
    [InlineData(6, "Sverre")]
    [InlineData(5, "Sverre", "Steef")]
    [InlineData(12, "Sverre", "Stefan")]
    public void SomLengtesKortsteNamenComprehension_GivesCorrectResult(int expectedResult, params string[] namen)
    {
        var result = Oefening.SomLengtesKortsteNamenComprehension([..namen]);
        
        Assert.Equal(expectedResult, result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesNothingOnEmptyList()
    {
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteMethod([]);
        
        Assert.Empty(result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesOnlyNameOnListWithOneName()
    {
        List<string> namen = ["Sverre"];
        List<string> expectedResult = ["Sverre"];
        
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteMethod(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteMethod_GivesNamesWithMostCommonLength()
    {
        List<string> namen = ["Sverre", "Stefan", "Erwin"];
        List<string> expectedResult = ["Sverre", "Stefan"];
        
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteMethod(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesNothingOnEmptyList()
    {
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteComprehension([]);
        
        Assert.Empty(result);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesOnlyNameOnListWithOneName()
    {
        List<string> namen = ["Sverre"];
        List<string> expectedResult = ["Sverre"];
        
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteComprehension(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void AlleNamenMetDeMeestVoorkomendeLengteComprehension_GivesNamesWithMostCommonLength()
    {
        List<string> namen = ["Sverre", "Stefan", "Erwin"];
        List<string> expectedResult = ["Sverre", "Stefan"];
        
        var result = Oefening.AlleNamenMetDeMeestVoorkomendeLengteComprehension(namen);
        
        foreach (var (expected, actual) in expectedResult.Zip(result))
            Assert.Equal(expected, actual);
    }
}