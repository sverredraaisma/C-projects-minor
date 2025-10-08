using Bunit;
using CAS.Frontend.Agents;
using CAS.Frontend.Agents.Commands;
using CAS.Frontend.Components.Pages;
using CAS.Frontend.Exceptions;
using CAS.Frontend.Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Error = CAS.Frontend.Agents.Error;

namespace CAS.Frontend.Test.Components.Pages;

public class ImportCursussenTest : TestContext
{
    private readonly Mock<ICursusAgent> _mockCursusAgent = new();
    
    public ImportCursussenTest()
    {
        Services.AddSingleton(_mockCursusAgent.Object);
    }

    [Fact]
    public void ImportCursussen_RendersWithCorrectInputs()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        
        //Assert
        Assert.Contains("Startdatum", render.Find("div.startdatum-input").InnerHtml);
        Assert.Contains("Einddatum", render.Find("div.einddatum-input").InnerHtml);
        Assert.Contains("Bestand", render.Find("div.cursusbestand-input").InnerHtml);
    }
    
    [Fact]
    public void ImportCursussen_ShowsErrorIfNoFileIsSelected()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        
        //Act
        render.Find("button[type=\"submit\"]").Click();
        
        //Assert
        Assert.Contains("Bestand is verplicht", render.Find("div.cursusbestand-input").InnerHtml);
    }

    [Fact]
    public void ImportCursussen_DisplaysErrorIfStartDateAfterEndDate()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        var fileToUpload = InputFileContent.CreateFromText("Text content", "Filename.txt");
        render.FindComponent<InputFile>().UploadFiles(fileToUpload);
        render.Find(".startdatum-input input").Change("06/10/2025");
        render.Find(".einddatum-input input").Change("05/10/2025");
        
        //Act
        render.Find("button[type=\"submit\"]").Click();
        
        //Assert
        Assert.Contains("Startdatum kan niet na einddatum liggen", render.Find("p.result-message").InnerHtml);
    }

    [Fact]
    public void ImportCursussen_DisplaysErrorIfAgentThrewException()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        var fileToUpload = InputFileContent.CreateFromText("Text content", "Filename.txt");
        render.FindComponent<InputFile>().UploadFiles(fileToUpload);

        _mockCursusAgent.Setup(a => a.ImportCursussen(It.IsAny<ImportCursussenCommand>()))
            .ThrowsAsync(new ImportFailedException(new Error
            {
                ErrorMessage = "Test error message",
                ErrorCode = "Test error code"
            }));
        
        //Act
        render.Find("button[type=\"submit\"]").Click();
        
        //Assert
        Assert.Contains("Test error message", render.Find("p.result-message").InnerHtml);
    }

    [Fact]
    public void ImportCursussen_SubmitsWithTheCorrectData()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        var fileToUpload = InputFileContent.CreateFromText("Text content", "Filename.txt");
        render.FindComponent<InputFile>().UploadFiles(fileToUpload);
        render.Find(".startdatum-input input").Change("2025/10/05");
        render.Find(".einddatum-input input").Change("2025/10/06");
        
        _mockCursusAgent.Setup(a => a.ImportCursussen(It.IsAny<ImportCursussenCommand>()))
            .ReturnsAsync(new ImportResult(1, 2, 3));
        
        //Act
        render.Find("button[type=\"submit\"]").Click();
        
        //Assert
        _mockCursusAgent.Verify(a => a.ImportCursussen(It.Is<ImportCursussenCommand>(c =>
            c.File.Name == "Filename.txt" &&
            c.StartDate == new DateOnly(2025, 10, 5) &&
            c.EndDate == new DateOnly(2025, 10, 6)
        )), Times.Once);
    }

    [Fact]
    public void ImportCursussen_DisplaysCorrectResultMessageOnSuccess()
    {
        //Arrange
        var render = RenderComponent<ImportCursussen>();
        var fileToUpload = InputFileContent.CreateFromText("Text content", "Filename.txt");
        render.FindComponent<InputFile>().UploadFiles(fileToUpload);
        _mockCursusAgent.Setup(a => a.ImportCursussen(It.IsAny<ImportCursussenCommand>()))
            .ReturnsAsync(new ImportResult(1, 2, 3));
        
        //Act
        render.Find("button[type=\"submit\"]").Click();

        //Assert
        Assert.Contains(
            "Er zijn 1 cursus(sen) en 2 cursusinstantie(s) toegevoegd en er zijn 3 duplicaat(en) gedetecteerd.", 
            render.Find("p.result-message").InnerHtml);
    }
}