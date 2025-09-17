namespace LINQOefeningen.Test;

public class Oefening2Test
{
    [Fact]
    public void Oefening2Max_IsCorrect()
    {
        Assert.Equal(66719, Oefening2.HighestCalorieCount(Oefening2.ReadDataFile()));
    }
    
    [Fact]
    public void Oefening2Top3_IsCorrect()
    {
        Assert.Equal(198551, Oefening2.TopThreeCalorieCount(Oefening2.ReadDataFile()));
    }
}