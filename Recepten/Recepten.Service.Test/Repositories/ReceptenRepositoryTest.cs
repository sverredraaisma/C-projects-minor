using Recepten.Service.EFMappings;
using Recepten.Service.Models;
using Recepten.Service.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Recepten.Service.Test.Repositories;

public class ReceptenRepositoryTest : IDisposable, IAsyncDisposable
{
    private DbContextOptions<ReceptenContext> _options;
    private SqliteConnection _connection;

    public ReceptenRepositoryTest()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        // These options will be used by the context instances in this test suite, including the connection opened above.
        _options = new DbContextOptionsBuilder<ReceptenContext>()
            .UseSqlite(_connection)
            .Options;

        // Ensure the database is created
        using var context = new ReceptenContext(_options);
        context.Database.EnsureCreated();
    }
    
    [Fact]
    public void Insert_ShouldAddReceptToDatabase()
    {
        var testRecept = GetTestRecept();
        using var context = new ReceptenContext(_options);
        var repository = new ReceptenRepository(context);
        
        repository.Insert(testRecept);

        using var assertContext = new ReceptenContext(_options);
        Assert.True(assertContext.Recepten.Any(recept => recept.Naam == testRecept.Naam));
    }
    
    [Fact]
    public void Insert_ShouldSetReceptNummerOnRecept()
    {
        var testRecept = GetTestRecept();
        using var context = new ReceptenContext(_options);
        var repository = new ReceptenRepository(context);
        
        repository.Insert(testRecept);

        Assert.NotNull(testRecept.ReceptNummer);
    }

    [Fact]
    public void GetAllRecepten_ShouldReturnAllRecepten()
    {
        using (var arrangeContext = new ReceptenContext(_options))
        {
            arrangeContext.Recepten.AddRange(GetTestRecept());
            arrangeContext.SaveChanges();
        }
        
        using var context = new ReceptenContext(_options);
        var repository = new ReceptenRepository(context);
        
        var recepten = repository.GetAllRecepten().ToList();
        
        Assert.Single(recepten);
        Assert.Equal("test de la recept", recepten.First().Naam);
    }

    [Fact]
    public void Delete_ShouldDeleteReceptFromDatabase()
    {
        var testRecept = GetTestRecept();
        using var arrangeContext = new ReceptenContext(_options);
        arrangeContext.Recepten.AddRange(testRecept);
        arrangeContext.SaveChanges();
        
        using var context = new ReceptenContext(_options);
        var repository = new ReceptenRepository(context);
        
        repository.Delete(testRecept);
        
        using var assertContext = new ReceptenContext(_options);
        Assert.False(assertContext.Recepten.Any(recept => recept.Naam == testRecept.Naam));
    }

    [Fact]
    public void GetAll_ShouldReturnAllRecepten_WithTheSameKeukenAsTheSameObject()
    {
        using var arrangeContext = new ReceptenContext(_options);
        var arrangeRepository = new ReceptenRepository(arrangeContext);
        arrangeRepository.Insert(GetTestRecept());
        arrangeRepository.Insert(GetTestRecept());
        
        using var context = new ReceptenContext(_options);
        var repository = new ReceptenRepository(context);
        
        var recepten = repository.GetAllRecepten().ToList();
        
        Assert.Equal(2, recepten.Count);
        Assert.Equal(recepten.Last().Keuken, recepten.First().Keuken);
    }

    [Fact]
    public void Update_ShouldUpdateReceptInDatabaseAndNotAddANewOne()
    {
        // Arrange
        using var arrangeContext = new ReceptenContext(_options);
        arrangeContext.Recepten.AddRange(GetTestRecept());
        arrangeContext.SaveChanges();
        var testRecept = arrangeContext.Recepten.First();
        
        // Act
        using (var context = new ReceptenContext(_options))
        {
            var repository = new ReceptenRepository(context);
            repository.Update(testRecept);
        }
        
        // Assert
        using var assertContext = new ReceptenContext(_options);
        Assert.Single(assertContext.Recepten);
    }

    [Fact]
    public void Update_ShouldUpdateValuesOfRecept()
    {
        // Arrange
        var testRecept = GetTestRecept();
        using (var arrangeContext = new ReceptenContext(_options))
        {
            arrangeContext.Recepten.AddRange(testRecept);
            arrangeContext.SaveChanges();
        }

        // Act
        using (var context = new ReceptenContext(_options))
        {
            var repository = new ReceptenRepository(context);
            testRecept.Naam = "test de la recept 2";
            repository.Update(testRecept);
        }
        
        // Assert
        using var assertContext = new ReceptenContext(_options);
        Assert.Equal("test de la recept 2", assertContext.Recepten.First().Naam);
    }

    [Fact]
    public void GetReceptenByNaam_ShouldGetOneReceptWithSimilarNaam()
    {
        // Arrange
        var testRecept = GetTestRecept();
        using (var arrangeContext = new ReceptenContext(_options))
        {
            arrangeContext.Recepten.AddRange(testRecept);
            arrangeContext.SaveChanges();
        }

        Recept result;
        // Act
        using (var context = new ReceptenContext(_options))
        {
            var repository = new ReceptenRepository(context);
            result = repository.GetReceptenByNaam("test");
        }
        
        // Assert
        Assert.Equal(testRecept.ReceptNummer, result.ReceptNummer);
    }

    private Recept GetTestRecept()
    {
        return new Recept
        {
            Naam = "test de la recept",
            Keuken = new Keuken { Naam = "Italiaans" },
            Ingrediënten = new List<Ingrediënt>
            {
                new() { Naam = "Kip", Hoeveelheid = 1, Eenheid = "stuk" },
                new() { Naam = "Rode Wijn", Hoeveelheid = 750, Eenheid = "ml" }
            }
        };
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.DisposeAsync();
    }
}