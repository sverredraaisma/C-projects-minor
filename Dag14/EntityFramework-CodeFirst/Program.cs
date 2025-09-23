using Microsoft.EntityFrameworkCore;

namespace EntityFramework_CodeFirst;

public class Program
{
    public static void Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<ReceptenContext>()
                .UseSqlServer("Server=localhost,1433;Database=Northwind;User=SA;Password=Geheim_101;TrustServerCertificate=True;MultipleActiveResultSets=True;")
                .Options;

        using (var context = new ReceptenContext(options))
        {
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();

        }
        
        Console.WriteLine("Database has been created");
    }
}