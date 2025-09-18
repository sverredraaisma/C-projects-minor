namespace FileSystemCleaner;

public class Program
{
    public static void Main(params string[] args)
    {
        Console.WriteLine("Welk folder wil je verwijderen?");
        var path = Console.ReadLine();

        FileSystemCleaner cleaner;

        try
        {
            cleaner = new FileSystemCleaner(path ?? "");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("Deze map bestaat niet.");
            return;
        }
        
        var results = cleaner.Results;

        Console.WriteLine("De volgende bestanden zijn gevonden:");
        foreach (var fileSystemInfo in results.Targets)
        {
            Console.WriteLine(fileSystemInfo.FullName);
        }
        
        Console.WriteLine();
        Console.WriteLine("totale grote directory: " + results.TotalSizeInBytes);
        Console.WriteLine("Te verwijderen bestanden grote: " + results.TargetSizeInBytes);
        Console.WriteLine("Percentage van folder te verwijderen: " + (int) results.PercentOfTargetSize + "%");
        
        Console.WriteLine("Wil je deze bestanden verwijderen? (y/n)");
        var answer = Console.ReadLine();

        if (answer != "y")
        {
            Console.WriteLine("Geen bestanden verwijderd.");
            return;
        }
        
        cleaner.DeleteTargets();
        Console.WriteLine("Bestanden verwijderd.");
    }
}