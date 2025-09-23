using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using EntityFramework_CodeFirst.Models;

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

            FillTestData(context);
        }
        
        Console.WriteLine("Database has been created");
    }
    
    private static void FillTestData(ReceptenContext context)
    {
        var keukens = new List<Keuken>
        {
            new() { Naam = "Italiaans" },
            new() { Naam = "Frans" },
            new() { Naam = "Belgisch" }
        };

        context.Keukens.AddRange(keukens);
        context.SaveChanges();

        var recepten = new List<Recept>
        {
            new()
            {
                Naam = "Spaghetti Bolognese",
                Keuken = keukens[0],
                Ingrediënten = new List<Ingrediënt>
                {
                    new() { Naam = "Spaghetti", Hoeveelheid = 500, Eenheid = "gram" },
                    new() { Naam = "Gehakt", Hoeveelheid = 400, Eenheid = "gram" },
                    new() { Naam = "Tomatensaus", Hoeveelheid = 500, Eenheid = "ml" }
                }
            },
            new()
            {
                Naam = "Coq au Vin",
                Keuken = keukens[1],
                Ingrediënten = new List<Ingrediënt>
                {
                    new() { Naam = "Kip", Hoeveelheid = 1, Eenheid = "stuk" },
                    new() { Naam = "Rode Wijn", Hoeveelheid = 750, Eenheid = "ml" }
                }
            }
        };

        context.Recepten.AddRange(recepten);
        context.SaveChanges();
    }
}