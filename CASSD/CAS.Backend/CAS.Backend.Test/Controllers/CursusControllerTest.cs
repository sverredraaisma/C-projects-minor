using CAS.Backend.Commands;
using CAS.Backend.Controllers;
using CAS.Backend.DTO;
using CAS.Backend.Exceptions;
using CAS.Backend.Models;
using CAS.Backend.Repositories;
using CAS.Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace CAS.Backend.Test.Controllers;

public class CursusControllerTest
{
    private readonly Mock<ICursusRepository> _repositoryMock;
    private readonly Mock<IInstantieImportService> _importServiceMock;
    private readonly CursusController _controller;

    public CursusControllerTest()
    {
        _repositoryMock = new Mock<ICursusRepository>();
        _importServiceMock = new Mock<IInstantieImportService>();
        _controller = new CursusController(_importServiceMock.Object, _repositoryMock.Object);
    }

    [Fact]
    public void GetAllCursusInstanties_ShouldMapInstantiesToDTO()
    {
        //Arrange
        _repositoryMock
            .Setup(r => r.GetPlannedCursussenQuery())
            .Returns(new List<CursusInstantie>
            {
                new()
                {
                    Datum = new DateOnly(2025, 10, 6),
                    Cursus = new Cursus
                    {
                        Code = "CNETIN",
                        Titel = "C# Programmeren",
                        Duur = 5
                    }
                }
            }.AsQueryable());
        
        //Act
        var result = _controller.GetAllCursusInstanties();
        
        //Assert
        Assert.Equivalent(
            new CursusInstantieDto
            {
                Code = "CNETIN",
                Titel = "C# Programmeren",
                Duur = 5,
                Datum = new DateOnly(2025, 10, 6)
            },
            result.First());
    }

    [Fact]
    public void ImportFile_ReturnsOkWithResultIfImportSuccessful()
    {
        //Arrange
        var importResult = new ImportResult(1, 2, 3);
        _importServiceMock
            .Setup(i => i.ImportFile(It.IsAny<Stream>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
            .Returns(importResult);
        
        //Act
        var result = _controller.ImportFile(new ImportCursussenCommand(new Mock<IFormFile>().Object, DateOnly.MinValue, DateOnly.MaxValue));
        
        //Assert
        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(importResult, ((OkObjectResult)result).Value);
    }

    [Fact]
    public void ImportFile_ReturnsBadRequestWithErrorIfImportFailed()
    {
        //Arrange
        _importServiceMock
            .Setup(i => i.ImportFile(It.IsAny<Stream>(), It.IsAny<DateOnly>(), It.IsAny<DateOnly>()))
            .Throws(new ImportFailedException("Import Failed Message"));
        
        //Act
        var result = _controller.ImportFile(new ImportCursussenCommand(new Mock<IFormFile>().Object, DateOnly.MinValue, DateOnly.MaxValue));
        
        //Assert
        Assert.IsType<BadRequestObjectResult>(result);
        var error = ((BadRequestObjectResult)result).Value;
        Assert.IsType<Error>(error);
        Assert.Equal("Import Failed Message", ((Error)error).ErrorMessage);
    }

    [Fact]
    public void GetCursusInstantiesWithinDateRange_ReturnsEmptyListIfNoDatesWithinRange()
    {
        //Arrange
        _repositoryMock.Setup(r => r.GetPlannedCursussenQuery())
            .Returns(
                new List<CursusInstantie>
                {
                    new()
                    {
                        Cursus = new Cursus
                        {
                            Code = "CNETIN",
                            Titel = "C# Programmeren",
                            Duur = 2
                        },
                        Datum = new DateOnly(2025, 10, 6)
                    }
                }.AsQueryable()
            );
        
        //Act
        var result = _controller.GetCursusInstantiesWithinDateRange(
            new GetCursusInstantiesWithinDateRangeCommand(
                new DateOnly(2025, 10, 8), new DateOnly(2025, 10, 9)));
        
        //Assert
        Assert.Empty(result);
    }

    [Fact]
    public void GetCursusInstantiesWithinDateRange_ReturnsObjectsAsDTO()
    {
        //Arrange
        _repositoryMock.Setup(r => r.GetPlannedCursussenQuery())
            .Returns(
                new List<CursusInstantie>
                {
                    new()
                    {
                        Cursus = new Cursus
                        {
                            Code = "CNETIN",
                            Titel = "C# Programmeren",
                            Duur = 2
                        },
                        Datum = new DateOnly(2025, 10, 6)
                    }
                }.AsQueryable()
            );
        
        //Act
        var result = _controller.GetCursusInstantiesWithinDateRange(
            new GetCursusInstantiesWithinDateRangeCommand(
                new DateOnly(2025, 10, 5), new DateOnly(2025, 10, 9))).ToList();
        
        //Assert
        Assert.Single(result);
        Assert.Equal("CNETIN", result.First().Code);
        Assert.Equal("C# Programmeren", result.First().Titel);
        Assert.Equal(2, result.First().Duur);
        Assert.Equal(new DateOnly(2025, 10, 6), result.First().Datum);
    }

    [Fact]
    public void GetCursusInstantiesWithinDateRange_ReturnsOnlyDatesWithinDateRange()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 2
        };
        
        _repositoryMock.Setup(r => r.GetPlannedCursussenQuery())
            .Returns(
                new List<CursusInstantie>
                {
                    new()
                    {
                        Cursus = cursus,
                        Datum = new DateOnly(2025, 10, 6)
                    },
                    new()
                    {
                        Cursus = cursus,
                        Datum = new DateOnly(2025, 10, 8)
                    },
                    new()
                    {
                        Cursus = cursus,
                        Datum = new DateOnly(2025, 10, 10)
                    }
                }.AsQueryable()
            );
        
        //Act
        var result = _controller.GetCursusInstantiesWithinDateRange(
            new GetCursusInstantiesWithinDateRangeCommand(
                new DateOnly(2025, 10, 8), new DateOnly(2025, 10, 9))).ToList();
        
        //Assert
        Assert.Single(result);
        Assert.Equal(new DateOnly(2025, 10, 8), result.First().Datum);
    }
    
    [Fact]
    public void GetCursusInstantiesWithinDateRange_ReturnsDatesWithinRangeSortedByDate()
    {
        //Arrange
        var cursus = new Cursus
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 2
        };

        _repositoryMock.Setup(r => r.GetPlannedCursussenQuery())
            .Returns(
                new List<CursusInstantie>
                {
                    new()
                    {
                        Cursus = cursus,
                        Datum = new DateOnly(2025, 10, 8)
                    },
                    new()
                    {
                        Cursus = cursus,
                        Datum = new DateOnly(2025, 10, 6)
                    }
                }.AsQueryable());
        
        //Act
        var result = _controller.GetCursusInstantiesWithinDateRange(
            new GetCursusInstantiesWithinDateRangeCommand(
                new DateOnly(2025, 10, 7), new DateOnly(2025, 10, 9))).ToList();
        
        //Assert
        Assert.Equal(2, result.Count());
        Assert.Equal(new DateOnly(2025, 10, 6), result.First().Datum);
        Assert.Equal(new DateOnly(2025, 10, 8), result.Last().Datum);
    }
}