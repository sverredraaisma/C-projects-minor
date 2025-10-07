using CAS.Backend.DTO;
using CAS.Backend.EFMappings;
using CAS.Backend.Exceptions;
using CAS.Backend.Models;
using CAS.Backend.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CAS.Backend.Test.Repositories;

public class CursusRepositoryTest : IDisposable, IAsyncDisposable
{
    private DbContextOptions<CasContext> _options;
    private SqliteConnection _connection;

    public CursusRepositoryTest()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        // These options will be used by the context instances in this test suite, including the connection opened above.
        _options = new DbContextOptionsBuilder<CasContext>()
            .UseSqlite(_connection)
            .Options;

        // Ensure the database is created
        using var context = new CasContext(_options);
        context.Database.EnsureCreated();
    }

    [Fact]
    public void GetPlannedCursussen_ShouldReturnCursusInstantiesInDatabase()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.CursusInstanties.AddRange(GetTestCursusInstantie());
            arrangeContext.SaveChanges();
        }
        
        using var context = new CasContext(_options);
        var repository = new CursusRepository(context);
        
        //Act
        var cursusInstanties = repository.GetPlannedCursussen().ToList();
        
        //Assert
        Assert.Single(cursusInstanties);
        Assert.Equivalent(new DateOnly(2024, 10, 6), cursusInstanties.First().Datum);
        Assert.Equal("CNETIN", cursusInstanties.First().Cursus.Code);
    }

    [Fact]
    public void GetPlannedCursussenQuery_ShouldReturnCursusInstantiesInDatabaseWithinQuery()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.CursusInstanties.AddRange(GetTestCursusInstantie());
            arrangeContext.SaveChanges();
        }
        
        using var context = new CasContext(_options);
        var repository = new CursusRepository(context);
        
        //Act
        var cursusInstanties = repository.GetPlannedCursussenQuery();
        
        //Assert
        Assert.IsAssignableFrom<IQueryable<CursusInstantie>>(cursusInstanties);
        Assert.Single(cursusInstanties);
        Assert.Equivalent(new DateOnly(2024, 10, 6), cursusInstanties.First().Datum);
        Assert.Equal("CNETIN", cursusInstanties.First().Cursus.Code);
    }

    [Fact]
    public void GetCursusByCode_ReturnsNullIfCursusOfSameCodeDoesNotExist()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.Cursussen.AddRange(GetTestCursus());
            arrangeContext.SaveChanges();
        }
        
        using var context = new CasContext(_options);
        var repository = new CursusRepository(context);
        
        //Act
        var cursus = repository.GetCursusByCode("INVALID");

        //Assert
        Assert.Null(cursus);
    }

    [Fact]
    public void GetCursusByCode_FindsCursusOfSameCodeIfExists()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.Cursussen.AddRange(GetTestCursus());
            arrangeContext.SaveChanges();
        }
        
        using var context = new CasContext(_options);
        var repository = new CursusRepository(context);
        
        //Act
        var cursus = repository.GetCursusByCode("CNETIN");

        //Assert
        Assert.NotNull(cursus);
        Assert.Equal("CNETIN", cursus.Code);
        Assert.Equal("C# Programmeren", cursus.Titel);
    }

    [Fact]
    public void PlanCursus_AddsCursusAndInstantieIfNeitherExists()
    {
        //Arrange
        using var actContext = new CasContext(_options);
        var repository = new CursusRepository(actContext);
        var cursusInstantie = GetTestCursusInstantie();
        
        //Act
        repository.PlanCursus(cursusInstantie);
        
        //Assert
        using var assertContext = new CasContext(_options);
        Assert.Equal(1, assertContext.Cursussen.Count());
        Assert.Equal(1, assertContext.CursusInstanties.Count());
    }
    
    [Fact]
    public void PlanCursus_AddsOnlyInstantieIfCursusExists()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.Cursussen.Add(GetTestCursus());
            arrangeContext.SaveChanges();
        }
        
        using var actContext = new CasContext(_options);
        var repository = new CursusRepository(actContext);
        var cursusInstantie = GetTestCursusInstantie();
        
        //Act
        repository.PlanCursus(cursusInstantie);
        
        //Assert
        using var assertContext = new CasContext(_options);
        Assert.Equal(1, assertContext.Cursussen.Count());
        Assert.Equal(1, assertContext.CursusInstanties.Count());
    }
    
    [Fact]
    public void PlanCursus_AddsNothingIfCursusInstantieExists()
    {
        //Arrange
        using (var arrangeContext = new CasContext(_options))
        {
            arrangeContext.CursusInstanties.Add(GetTestCursusInstantie());
            arrangeContext.SaveChanges();
        }
        
        using var actContext = new CasContext(_options);
        var repository = new CursusRepository(actContext);
        var cursusInstantie = GetTestCursusInstantie();
        
        //Act
        repository.PlanCursus(cursusInstantie);
        
        //Assert
        using var assertContext = new CasContext(_options);
        Assert.Equal(1, assertContext.Cursussen.Count());
        Assert.Equal(1, assertContext.CursusInstanties.Count());
    }
    
    private static CursusInstantie GetTestCursusInstantie()
    {
        return new CursusInstantie
        {
            Cursus = GetTestCursus(),
            Datum = new DateOnly(2024, 10, 6)
        };
    }

    private static Cursus GetTestCursus()
    {
        return new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 5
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