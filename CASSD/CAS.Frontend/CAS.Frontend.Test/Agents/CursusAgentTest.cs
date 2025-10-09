using CAS.Frontend.Agents;
using CAS.Frontend.Agents.Commands;
using CAS.Frontend.Exceptions;
using CAS.Frontend.Models;
using Flurl.Http.Testing;
using Microsoft.AspNetCore.Components.Forms;
using Moq;

namespace CAS.Frontend.Test.Agents;

public class CursusAgentTest : IDisposable
{
    private readonly HttpTest _httpTest = new();
    
    public void Dispose()
    {
        _httpTest.Dispose();
    }
    
    [Fact]
    public void GetCursusInstanties_CallsCorrectEndpoint()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);

        // Act
        agent.GetCursusInstanties();

        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/GetCursusInstanties")
            .WithVerb(HttpMethod.Get)
            .Times(1);
    }
    
    
    [Fact]
    public void GetCursusInstanties_ReturnsCorrectDataOnSuccess()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);

        var responseObject = new CursusInstantie
        {
            Code = "CNETIN",
            Titel = "C# Programmeren",
            Duur = 5,
            Datum = new DateOnly(2025, 10, 6)
        };
        _httpTest
            .RespondWithJson(new List<CursusInstantie> { responseObject });

        // Act
        var cursusInstanties = agent.GetCursusInstanties();

        // Assert
        var instanties = cursusInstanties.ToList();
        Assert.Single(instanties);
        Assert.Equivalent(responseObject, instanties.First());
    }

    [Fact]
    public async Task ImportCursussen_CallsCorrectEndpoint()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);
        var fileMock = new Mock<IBrowserFile>();
        fileMock.Setup(f => f.OpenReadStream(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .Returns(new MemoryStream([1, 2, 3]));
        var command = new ImportCursussenCommand(fileMock.Object, DateOnly.MinValue, DateOnly.MaxValue);
        
        // Act
        await agent.ImportCursussen(command);

        // Assert
        _httpTest.ShouldHaveCalled("https://test.com/api/ImportFile")
            .WithVerb(HttpMethod.Post)
            .Times(1);
    }

    [Fact]
    public async Task ImportCursussen_ReturnsImportResultOnSuccess()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);
        var fileMock = new Mock<IBrowserFile>();
        fileMock.Setup(f => f.OpenReadStream(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .Returns(new MemoryStream([1, 2, 3]));
        var command = new ImportCursussenCommand(fileMock.Object, DateOnly.MinValue, DateOnly.MaxValue);
        var responseObject = new ImportResult(1, 2, 3);
        
        _httpTest
            .RespondWithJson(responseObject);

        // Act
        var result = await agent.ImportCursussen(command);

        // Assert
        Assert.Equivalent(responseObject, result);
    }
    
    [Fact]
    public async Task ImportCursussen_ThrowsImportFailedExceptionOnFailure()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);
        var fileMock = new Mock<IBrowserFile>();
        fileMock.Setup(f => f.OpenReadStream(It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .Returns(new MemoryStream([1, 2, 3]));
        var command = new ImportCursussenCommand(fileMock.Object, DateOnly.MinValue, DateOnly.MaxValue);
        var responseObject = new Error
        {
            ErrorCode = "ImportFailed",
            ErrorMessage = "Import Failed Message"
        };
        
        _httpTest
            .RespondWithJson(responseObject, 400);

        // Act
        var act = async () => await agent.ImportCursussen(command);

        // Assert
        var exception = await Assert.ThrowsAsync<ImportFailedException>(act);
        var result = exception.Error;
        Assert.Equivalent(responseObject, result);
    }

    [Fact]
    public async Task GetCursusInstantiesWithinWeek_FetchesCorrectEndpointWithCommand()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);
        
        _httpTest
            .RespondWithJson(new List<CursusInstantie>());

        // Act
        await agent.GetCursusInstantiesWithinWeek(2025, 41);

        // Assert
        _httpTest
            .ShouldHaveCalled("https://test.com/api/GetCursusInstantiesWithinDateRange")
            .WithVerb(HttpMethod.Post)
            .WithRequestJson(new { StartDate = new DateOnly(2025, 10, 6), EndDate = new DateOnly(2025, 10, 12) });
    }
    
    
    [Fact]
    public async Task GetCursusInstantiesWithinWeek_ReturnsExpectedData()
    {
        // Arrange
        var agentUrl = new AgentUrl<CursusAgent>("https://test.com/api");
        var agent = new CursusAgent(agentUrl);
        var responseObject = new List<CursusInstantie>
        {
            new()
            {
                Code = "CNETIN",
                Titel = "C# Programmeren",
                Duur = 5,
                Datum = new DateOnly(2025, 10, 6)
            }
        };
        
        
        _httpTest
            .RespondWithJson(responseObject);

        // Act
        var result = await agent.GetCursusInstantiesWithinWeek(2025, 41);

        // Assert
        Assert.Equivalent(responseObject, result);
    }
}
