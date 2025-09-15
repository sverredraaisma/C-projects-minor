using System.Text.RegularExpressions;

namespace RegexOefening;

public class Oefening
{
    private static Regex _regex = new (@"^-?\d{1,3}(?:,\d{3})*\.\d{2}$", RegexOptions.Compiled);
    
    private bool OefeningRegex(string input)
    {
        return _regex.IsMatch(input);
    }
    
    [Fact]
    public void StringBegintOptioneelMetEenStreepje()
    {
        var testString = "-7.23";
        
        var result = OefeningRegex(testString);
        
        Assert.True(result);
    }

    [Fact]
    public void StringHeeftEenRijtjeCijfers()
    {
        var testString = "123.45";
        
        var result = OefeningRegex(testString);
        
        Assert.True(result);
    }
    
    [Fact]
    public void StringMagNietBeginnenMetEenPlus()
    {
        var testString = "+7.23";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }

    [Fact]
    public void StringMoetBeginnenMetEenRijtjeCijfers()
    {
        var testString = "pi";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }
    
    [Fact]
    public void StringHeeftEenPunt()
    {
        var testString = "1.00";
        
        var result = OefeningRegex(testString);
        
        Assert.True(result);
    }
    
    [Fact]
    public void StringFaaltZonderPunt()
    {
        var testString = "737";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }

    [Fact]
    public void StringEindigtOp2Cijfers()
    {
        var testString = "00.80";
        
        var result = OefeningRegex(testString);
        
        Assert.True(result);
    }
    
    [Fact]
    public void StringFaaltMetMinderDan2CijfersOpEind()
    {
        var testString = "1.0";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }
    
    [Fact]
    public void StringFaaltMetMeerDan2CijfersOpEind()
    {
        var testString = "12.345";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }
    
    [Fact]
    public void StringMagEenKommaAlsDuizendSeperatorGebruiken()
    {
        var testString = "1,234.56";
        
        var result = OefeningRegex(testString);
        
        Assert.True(result);
    }
    
    [Fact]
    public void StringMoetEenKommaAlsDuizendSeperatorGebruiken()
    {
        var testString = "1234.56";
        
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }
    
    [Theory]
    [InlineData("23,45,67.89")]
    [InlineData("234,5.60")]
    public void StringMagNietDeKommaOpDeVerkeerdePlekHebben(string testString)
    {
        var result = OefeningRegex(testString);
        
        Assert.False(result);
    }
    
}