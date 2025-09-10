using EnumOefening;

namespace Dag07.EnumOefening.Test;

public class ValutaTests
{
    [Fact]
    public void ToStringReturnsCorrectString()
    {
        var valuta = new Valuta(MuntSoort.Euro, 1);
        
        var result = valuta.ToString();
        
        Assert.Equal("1,00 EUR", result);
    }
    
    [Fact]
    public void MuntSoortGetsConvertedCorrectly()
    {
        var initial = new Valuta(MuntSoort.Euro, 1);

        var result = initial.ConvertTo(MuntSoort.Gulden);
        
        Assert.Equal(MuntSoort.Gulden, result.MuntSoort);
        Assert.Equal(2.20371M, result.Bedrag);
    }
    
    [Theory]
    [InlineData(MuntSoort.Gulden, 10, MuntSoort.Euro, "4,54 EUR")]
    [InlineData(MuntSoort.Gulden, 100, MuntSoort.Euro, "45,38 EUR")]
    [InlineData(MuntSoort.Gulden, 1000, MuntSoort.Euro, "453,78 EUR")]
    [InlineData(MuntSoort.Dukaat, 10, MuntSoort.Gulden, "51,00 Hfl")]
    [InlineData(MuntSoort.Dukaat, 100, MuntSoort.Gulden, "510,00 Hfl")]
    [InlineData(MuntSoort.Dukaat, 1000, MuntSoort.Gulden, "5100,00 Hfl")]
    [InlineData(MuntSoort.Euro, 10, MuntSoort.Gulden, "22,04 Hfl")]
    [InlineData(MuntSoort.Euro, 100, MuntSoort.Gulden, "220,37 Hfl")]
    [InlineData(MuntSoort.Euro, 1000, MuntSoort.Gulden, "2203,71 Hfl")]
    public void ValueGetsConvertedCorrectly(MuntSoort startMunt, decimal bedrag, MuntSoort doelMunt, string expectedString)
    {
        var startValuta = new Valuta(startMunt, bedrag);
        
        var result = startValuta.ConvertTo(doelMunt);
        
        Assert.Equal(expectedString, result.ToString());
    }

    [Fact]
    public void ValutaAddCorrectly()
    {
        var valuta1 = new Valuta(MuntSoort.Euro, 1);
        var valuta2 = new Valuta(MuntSoort.Gulden, 2);

        var result = valuta1 + valuta2;
        
        Assert.Equal("1,91 EUR", result.ToString());
    }

    [Fact]
    public void ValutaMultipliesCorrectly()
    {
        var valuta = new Valuta(MuntSoort.Euro, 1);
        
        var result = valuta * 2;
        
        Assert.Equal("2,00 EUR", result.ToString());
    }

    [Fact]
    public void ValutaCompareCorrectly()
    {
        var valuta = new Valuta(MuntSoort.Euro, 2);
        var convertedValuta = valuta.ConvertTo(MuntSoort.Gulden);
        var otherValuta = new Valuta(MuntSoort.Gulden, 2);

        Assert.True(convertedValuta == valuta);
        Assert.True(valuta != otherValuta);
        Assert.False(convertedValuta != valuta);
        Assert.False(valuta == otherValuta);
    }

    [Fact]
    public void ValutaImplicitlyConvertsToDecimal()
    {
        var valuta = new Valuta(MuntSoort.Euro, 3m);
        
        decimal result = valuta;
        
        Assert.Equal(3m, result);
    }

    [Fact]
    public void ValutaImplicitlyConvertsFromDecimal()
    {
        var number = 3m;
        
        Valuta result = number;
        
        Assert.Equal(MuntSoort.Euro, result.MuntSoort);
        Assert.Equal(3m, result.Bedrag);
    }
}