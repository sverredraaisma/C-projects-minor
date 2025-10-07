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
    private Mock<ICursusRepository> _repositoryMock;
    private Mock<IInstantieImportService> _importServiceMock;
    private CursusController _controller;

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
            new CursusInstantieDTO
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
}