using EnumOefening;

namespace Dag07.EnumOefening.Test;

public class MuntSoortTests
{
    [Theory]
    [InlineData(MuntSoort.Euro, "geldig")]
    [InlineData(MuntSoort.Dukaat, "niet geldig")]
    [InlineData(MuntSoort.Gulden, "niet geldig")]
    [InlineData(MuntSoort.Florijn, "niet geldig")]
    public void IsGeldigInNederland(MuntSoort muntSoort, string expectedResult)
    {
        var result = Program.GeldigInNederland(muntSoort);
        
        Assert.Equal(expectedResult, result);
    }

    [Theory]
    [InlineData(MuntSoort.Dukaat, "HD")]
    [InlineData(MuntSoort.Florijn, "fl")]
    [InlineData(MuntSoort.Euro, "EUR")]
    [InlineData(MuntSoort.Gulden, "Hfl")]
    public void MuntSoortHasCode(MuntSoort muntSoort, string expectedCode)
    {
        var result = muntSoort.Code();
        
        Assert.Equal(expectedCode, result);
    }
    
    [Theory]
    [InlineData("HD", MuntSoort.Dukaat)]
    [InlineData("fl", MuntSoort.Florijn)]
    [InlineData("EUR", MuntSoort.Euro)]
    [InlineData("Hfl", MuntSoort.Gulden)]
    public void MuntSoortFromCode(string code, MuntSoort expectedMuntSoort)
    {
        var result = code.ToMuntSoort();
        
        Assert.Equal(expectedMuntSoort, result);
    }

    [Fact]
    public void InvalidCodeThrowsValutaException()
    {
        void Act()
        {
            "invalid".ToMuntSoort();
        }
        
        Assert.Throws<InvalidValutaException>(Act);
    }
}