namespace LINQOefeningen;

public class Oefening2
{
    public static int HighestCalorieCount(IEnumerable<IEnumerable<int>> perPersonCalories)
        => perPersonCalories.Select(c => c.Sum()).Max();
    
    public static int TopThreeCalorieCount(IEnumerable<IEnumerable<int>> perPersonCalories)
        => perPersonCalories.Select(c => c.Sum()).OrderByDescending(i => i).Take(3).Sum();

    public static List<List<int>> ReadDataFile()
    {
        var data = File.ReadAllLines("../../../Data.txt");
        if (data.Length == 0) return [];
        
        var output = new List<List<int>>();
        var currentPerson = new List<int>();
        
        foreach (var line in data)
        {
            try
            {
                currentPerson.Add(int.Parse(line));
            }
            catch (FormatException)
            {
                output.Add(currentPerson);
                currentPerson = [];
            }
        }
        
        return output;
    }
}