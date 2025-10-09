using CAS.Backend.DTO;
using CAS.Backend.Exceptions;
using CAS.Backend.Models;
using CAS.Backend.Repositories;
using CAS.Backend.Services;
using Moq;

namespace CAS.Backend.Test.Services;

public class InstantieImportServiceTest
{
    private readonly Mock<ICursusRepository> _repositoryMock;
    private readonly InstantieImportService _importService;

    public InstantieImportServiceTest()
    {
        _repositoryMock = new Mock<ICursusRepository>();
        _importService = new InstantieImportService(_repositoryMock.Object);
    }

    
    [Fact]
    public void ImportFile_DoesNothingWithEmptyStream()
    {
        //Act
        var result = _importService.ImportFile(new MemoryStream(), DateOnly.MinValue, DateOnly.MaxValue);
        
        //Assert
        Assert.Equal(
            new ImportResult(0, 0, 0), 
            result);
    }
    
    [Fact]
    public void ImportFile_AddsInstantieToDatabaseAndGivesCorrectResult()
    {
        //Arrange
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns((Cursus?)null);

        //Act
        var result = _importService.ImportFile(GetCorrectFileStream(), DateOnly.MinValue, DateOnly.MaxValue);
        
        //Assert
        Assert.Equal(
            new ImportResult(1, 1, 0), 
            result);
        _repositoryMock.Verify(r => r.PlanCursus(
            It.Is<CursusInstantie>(
                i => i.Cursus.Titel == "C# Programmeren" &&
                     i.Cursus.Code == "CNETIN" &&
                     i.Cursus.Duur == 5 &&
                     i.Datum.Equals(new DateOnly(2025, 10, 6))
                )
            ));
    }
    
    [Fact]
    public void ImportFile_ReusesCursusAndGivesCorrectResult()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 5
        };
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns(cursus);

        //Act
        var result = _importService.ImportFile(GetCorrectFileStream(), DateOnly.MinValue, DateOnly.MaxValue);
        
        //Assert
        Assert.Equal(
            new ImportResult(0, 1, 0), 
            result);
        _repositoryMock.Verify(r => r.PlanCursus(
            It.Is<CursusInstantie>(
                i => i.Cursus == cursus &&
                     i.Datum.Equals(new DateOnly(2025, 10, 6))
            )
        ));
    }
    
    [Fact]
    public void ImportFile_IgnoresDuplicatesAndGivesCorrectResult()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 5
        };
        
        cursus.CursusInstanties = new List<CursusInstantie>
        {
            new ()
            {
                Cursus = cursus,
                Datum = new DateOnly(2025, 10, 6)
            }
        };
        
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns(cursus);

        //Act
        var result = _importService.ImportFile(GetCorrectFileStream(), DateOnly.MinValue, DateOnly.MaxValue);
        
        //Assert
        Assert.Equal(
            new ImportResult(0, 0, 1), 
            result);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
    }
    
    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusHasConflictingTitleAndDoesNotAddAnythingToTheDatabase()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "Not C# Programmeren",
            Duur = 5
        };
        
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns(cursus);

        //Act
        var act = () => _importService.ImportFile(GetCorrectFileStream(), DateOnly.MinValue, DateOnly.MaxValue);

        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 2.", exception.Message);
    }
    
    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusHasConflictingDuurAndDoesNotAddAnythingToTheDatabase()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 2
        };
        
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns(cursus);

        //Act
        var act = () => _importService.ImportFile(GetCorrectFileStream(), DateOnly.MinValue, DateOnly.MaxValue);

        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 3.", exception.Message);
    }

    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusDataHasIncorrectOrder()
    {
        //Act
        var act = () => _importService.ImportFile(
            new MemoryStream(
            """
            Titel: C# Programmeren
            Duur: 5 dagen
            Cursuscode: CNETIN
            Startdatum: 6/10/2025
            """.Select(c => (byte)c).ToArray()),
            DateOnly.MinValue, 
            DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 2.", exception.Message);
    }

    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusDataHasMissingItems()
    {
        //Act
        var act = () => _importService.ImportFile(
            new MemoryStream("""
                             Titel: C# Programmeren
                             Cursuscode: CNETIN
                             Startdatum: 6/10/2025
                             """.Select(c => (byte)c).ToArray()),
            DateOnly.MinValue, 
            DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 3.", exception.Message);
    }

    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusDataHasWrongDateSeparators()
    {
        //Act
        var act = () => _importService.ImportFile(
            new MemoryStream("""
                             Titel: C# Programmeren
                             Cursuscode: CNETIN
                             Duur: 5 dagen
                             Startdatum: 6-10-2025
                             """.Select(c => (byte)c).ToArray()),
            DateOnly.MinValue, 
            DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 4.", exception.Message);
    }

    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusDataHasIncompleteDuur()
    {
        //Act
        var act = () => _importService.ImportFile(
            new MemoryStream("""
                             Titel: C# Programmeren
                             Cursuscode: CNETIN
                             Duur: 5
                             Startdatum: 6/10/2025
                             """.Select(c => (byte)c).ToArray()),
            DateOnly.MinValue, 
            DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 3.", exception.Message);
    }

    [Fact]
    public void ImportFile_ThrowsExceptionIfCursusDataDoesNotHaveSeparators()
    {
        //Act
        var act = () => _importService.ImportFile(
            new MemoryStream("""
                             Titel: C# Programmeren
                             Cursuscode: CNETIN
                             Duur: 5 dagen
                             Startdatum: 6/10/2025
                             Titel: Java Persistence API
                             Cursuscode: JPA
                             Duur: 2 dagen
                             Startdatum: 9/10/2025
                             """.Select(c => (byte)c).ToArray()),
            DateOnly.MinValue, 
            DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Never);
        Assert.Equal("Bestand is niet in correct formaat op regel 5.", exception.Message);
    }
    
    [Fact]
    public void ImportFile_AddsInstantiesFromGoedVoorbeeldToDatabaseAndGivesCorrectResult()
    {
        //Arrange
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns((Cursus?)null);

        //Act
        var result = _importService.ImportFile(GetGoedVoorbeeldStream(), new DateOnly(2025, 10, 8), new DateOnly(2025, 10, 20));
        
        //Assert
        Assert.Equal(
            new ImportResult(2, 3, 1), 
            result);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Exactly(3));
    }

    [Theory]
    [InlineData(0, 10, 2025)]
    [InlineData(9, 0, 2025)]
    [InlineData(9, 10, 0)]
    [InlineData(32, 10, 2025)]
    [InlineData(9, 13, 2025)]
    [InlineData(9, 10, 10000)]
    public void ImportFile_ThrowsExceptionIfDateIsInvalid(int day, int month, int year)
    {
        //Arrange
        var inputStream = new MemoryStream($"""
                                        Titel: C# Programmeren
                                        Cursuscode: CNETIN
                                        Duur: 5 dagen
                                        Startdatum: {day}/{month}/{year}
                                        """.Select(c => (byte)c).ToArray());
        
        //Act
        var act = () => _importService.ImportFile(inputStream, DateOnly.MinValue, DateOnly.MaxValue);
        
        //Assert
        var exception = Assert.Throws<ImportFailedException>(act);
        Assert.Equal("Bestand is niet in correct formaat op regel 4.", exception.Message);
    }

    [Fact]
    public void ImportFile_OnlyImportsDatesWithinRange()
    {
        //Arrange
        _repositoryMock
            .Setup(r => r.GetCursusByCode(It.IsAny<string>()))
            .Returns((Cursus?)null);
        var inputStream = new MemoryStream("""
                                            Titel: Java Persistence API
                                            Cursuscode: JPA
                                            Duur: 2 dagen
                                            Startdatum: 8/10/2025
                                            
                                            Titel: Java Persistence API
                                            Cursuscode: JPA
                                            Duur: 2 dagen
                                            Startdatum: 9/10/2025
                                            
                                            Titel: Java Persistence API
                                            Cursuscode: JPA
                                            Duur: 2 dagen
                                            Startdatum: 10/10/2025
                                            
                                            Titel: Java Persistence API
                                            Cursuscode: JPA
                                            Duur: 2 dagen
                                            Startdatum: 11/10/2025
                                            
                                            Titel: Java Persistence API
                                            Cursuscode: JPA
                                            Duur: 2 dagen
                                            Startdatum: 12/10/2025
                                            """.Select(c => (byte)c).ToArray());
        
        //Act
        var result = _importService.ImportFile(
            inputStream, 
            new DateOnly(2025, 10, 10), 
            new DateOnly(2025, 10, 11));
        
        //Assert
        Assert.Equal(
            new ImportResult(1, 3, 0), 
            result);
        _repositoryMock.Verify(r => r.PlanCursus( It.IsAny<CursusInstantie>()), Times.Exactly(3));
    }

    private static Stream GetCorrectFileStream()
    {
        return new MemoryStream("""
                                Titel: C# Programmeren
                                Cursuscode: CNETIN
                                Duur: 5 dagen
                                Startdatum: 6/10/2025
                                """.Select(c => (byte)c).ToArray());
    }

    private static Stream GetGoedVoorbeeldStream()
    {
        return new MemoryStream("""
                                Titel: C# Programmeren
                                Cursuscode: CNETIN
                                Duur: 5 dagen
                                Startdatum: 6/10/2025

                                Titel: Java Persistence API
                                Cursuscode: JPA
                                Duur: 2 dagen
                                Startdatum: 14/10/2025

                                Titel: C# Programmeren
                                Cursuscode: CNETIN
                                Duur: 5 dagen
                                Startdatum: 13/10/2025

                                Titel: Java Persistence API
                                Cursuscode: JPA
                                Duur: 2 dagen
                                Startdatum: 6/10/2025

                                Titel: C# Programmeren
                                Cursuscode: CNETIN
                                Duur: 5 dagen
                                Startdatum: 6/10/2025
                                """.Select(c => (byte)c).ToArray());
    }
}