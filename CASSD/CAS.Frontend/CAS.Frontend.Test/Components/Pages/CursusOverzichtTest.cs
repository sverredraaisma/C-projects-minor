using System.Globalization;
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
        _mockCursusAgent.Setup(c => c.GetCursusInstantiesWithinWeek(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync( new List<CursusInstantie>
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
    
    [Fact]
    public void CursusOverzicht_DisplaysCursusInstanties()
    {
        _mockCursusAgent.Setup(c => c.GetCursusInstantiesWithinWeek(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync( new List<CursusInstantie>
            {
                new()
                {
                    Code = "CNETIN",
                    Titel = "C# Programmeren",
                    Duur = 5,
                    Datum = new DateOnly(2025, 10, 6)
                },
                new()
                {
                    Code = "JPA",
                    Titel = "Java Persistence API",
                    Duur = 2,
                    Datum = new DateOnly(2025, 10, 8)
                }
            });
        
        var render = RenderComponent<CursusOverzicht>();

        Assert.Equal(2, render.FindAll("table tbody tr").Count);
    }
    
    [Fact]
    public void CursusOverzicht_DisplaysCurrentWeekByDefault()
    {
        _mockCursusAgent.Setup(c => c.GetCursusInstantiesWithinWeek(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync( new List<CursusInstantie>());
        var currentYear = DateTime.Today.Year;
        var currentWeek = ISOWeek.GetWeekOfYear(DateTime.Today);
        
        RenderComponent<CursusOverzicht>();
        
        _mockCursusAgent.Verify(c => c.GetCursusInstantiesWithinWeek(currentYear, currentWeek), Times.Once);
    }
    
    [Fact]
    public void CursusOverzicht_DisplaysSelectedWeekIfSelected()
    {
        _mockCursusAgent.Setup(c => c.GetCursusInstantiesWithinWeek(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync( new List<CursusInstantie>());
        
        var render = RenderComponent<CursusOverzicht>();
        render.SetParametersAndRender(pb => 
            pb.Add(p => p.Jaar, 2025)
              .Add(p => p.Week, 10));
        
        _mockCursusAgent.Verify(c => c.GetCursusInstantiesWithinWeek(2025, 10), Times.Once);
    }
}