using Bunit;
using CAS.Frontend.Agents;
using CAS.Frontend.Components.Pages;
using CAS.Frontend.Models;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace CAS.Frontend.Test.Components.Pages;

public class CursusOverzichtTest : TestContext
{
    private readonly Mock<ICursusAgent> _mockCursusAgent = new();
    
    public CursusOverzichtTest()
    {
        Services.AddSingleton(_mockCursusAgent.Object);
    }

    [Fact]
    public void CursusOverzicht_DisplaysCursusInstantie()
    {
        _mockCursusAgent.Setup(c => c.GetCursusInstanties())
            .Returns(new List<CursusInstantie>
            {
                new()
                {
                    Code = "CNETIN",
                    Titel = "C# Programmeren",
                    Duur = 5,
                    Datum = new DateOnly(2025, 10, 6)
                }
            });
        
        var render = RenderComponent<CursusOverzicht>();

        Assert.Single(render.FindAll("table tbody tr"));
        Assert.Contains("C# Programmeren", render.Find("table tbody tr td.cursus-titel").InnerHtml);
        Assert.Contains("6/10/2025", render.Find("table tbody tr td.cursus-datum").InnerHtml);
        Assert.Contains("5", render.Find("table tbody tr td.cursus-duur").InnerHtml);
    }
}