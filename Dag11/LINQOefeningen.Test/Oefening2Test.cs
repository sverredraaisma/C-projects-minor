namespace LINQOefeningen.Test;

public class Oefening2Test
{
    [Fact]
    public void Oefening2Max_IsCorrect()
    {
        var data = Oefening2.ReadDataFile();
        
        var result = Oefening2.HighestCalorieCount(data);
        
        Assert.Equal(66719, result);
    }
    
    [Fact]
    public void Oefening2Top3_IsCorrect()
    {
        
        var data = Oefening2.ReadDataFile();
        
        var result = Oefening2.TopThreeCalorieCount(data);
        
        Assert.Equal(198551, result);
    }
}