using System.Globalization;
using Bunit;
using Bunit.TestDoubles;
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
        //Arrange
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
        
        //Act
        var render = RenderComponent<CursusOverzicht>(pb => pb.Add(p => p.Jaar, 2025).Add(p => p.Week, 1));

        //Assert
        Assert.Single(render.FindAll("table tbody tr"));
        Assert.Contains("C# Programmeren", render.Find("table tbody tr td.cursus-titel").InnerHtml);
        Assert.Contains("6/10/2025", render.Find("table tbody tr td.cursus-datum").InnerHtml);
        Assert.Contains("5", render.Find("table tbody tr td.cursus-duur").InnerHtml);
    }
    
    [Fact]
    public void CursusOverzicht_DisplaysCursusInstanties()
    {
        //Arrange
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
        
        //Act
        var render = RenderComponent<CursusOverzicht>(pb => pb.Add(p => p.Jaar, 2025).Add(p => p.Week, 1));

        //Assert
        Assert.Equal(2, render.FindAll("table tbody tr").Count);
    }
    
    [Fact]
    public void CursusOverzicht_RedirectsToCurrentWeekByDefault()
    {
        //Arrange
        var currentYear = ISOWeek.GetYear(DateTime.Today);
        var currentWeek = ISOWeek.GetWeekOfYear(DateTime.Today);
        
        //Act
        RenderComponent<CursusOverzicht>();
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/{currentYear}/{currentWeek}", navigationManager.Uri);
    }
    
    [Fact]
    public void CursusOverzicht_DisplaysSelectedWeekIfSelected()
    {
        _mockCursusAgent.Setup(c => c.GetCursusInstantiesWithinWeek(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync( new List<CursusInstantie>());
        
        RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, 2025)
                .Add(p => p.Week, 10));
        
        _mockCursusAgent.Verify(c => c.GetCursusInstantiesWithinWeek(2025, 10), Times.Once);
    }

    [Fact]
    public void CursusOverzicht_RedirectsToSelectedWeek_WhenWeekSelectionIsChanged()
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, 2025)
                .Add(p => p.Week, 10));
        
        //Act
        render.Find(".week-input input").Change("11");
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/2025/11", navigationManager.Uri);
    }
    
    [Fact]
    public void CursusOverzicht_RedirectsToSelectedJaar_WhenJaarSelectionIsChanged()
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, 2025)
                .Add(p => p.Week, 10));
        
        //Act
        render.Find(".jaar-input input").Change("2024");
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/2024/10", navigationManager.Uri);
    }

    [Theory]
    [InlineData(0, 1, 2025)]
    [InlineData(53, 52, 2025)]
    [InlineData(54, 53, 2026)]
    public void CursusOverzicht_RedirectsToClosestValidWeek_WhenWeekSelectedInvalid(int selectedWeek, int expectedWeek,
        int jaar)
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, jaar)
                .Add(p => p.Week, 10));
        
        //Act
        render.Find(".week-input input").Change(selectedWeek.ToString(CultureInfo.InvariantCulture));
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/{jaar}/{expectedWeek}", navigationManager.Uri);
    }
    
    
    [Theory]
    [InlineData(0, 1)]
    [InlineData(10000, 9999)]
    public void CursusOverzicht_RedirectsToClosestValidJaar_WhenJaarSelectedInvalid(int selectedJaar, int expectedJaar)
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, 2025)
                .Add(p => p.Week, 10));
        
        //Act
        render.Find(".jaar-input input").Change(selectedJaar.ToString(CultureInfo.InvariantCulture));
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/{expectedJaar}/10", navigationManager.Uri);
    }
    
    [Theory]
    [InlineData(1, 2, 2025, 2025)]
    [InlineData(52, 1, 2025, 2026)]
    [InlineData(52, 53, 2026, 2026)]
    [InlineData(53, 1, 2026, 2027)]
    public void CursusOverzicht_RedirectsToNextWeek_WhenNextWeekIsClicked(int selectedWeek, int expectedWeek,
        int selectedJaar, int expectedJaar)
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, selectedJaar)
                .Add(p => p.Week, selectedWeek));
        
        //Act
        render.Find("button.next-week-button").Click();
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/{expectedJaar}/{expectedWeek}", navigationManager.Uri);
    }
    
    [Theory]
    [InlineData(2, 1, 2025, 2025)]
    [InlineData(1, 52, 2026, 2025)]
    [InlineData(53, 52, 2026, 2026)]
    [InlineData(1, 53, 2027, 2026)]
    public void CursusOverzicht_RedirectsToPreviousWeek_WhenPreviousWeekIsClicked(int selectedWeek, int expectedWeek,
        int selectedJaar, int expectedJaar)
    {
        //Arrange
        var render = RenderComponent<CursusOverzicht>(pb => 
            pb.Add(p => p.Jaar, selectedJaar)
                .Add(p => p.Week, selectedWeek));
        
        //Act
        render.Find("button.previous-week-button").Click();
        
        //Assert
        var navigationManager = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Contains($"/CursusOverzicht/{expectedJaar}/{expectedWeek}", navigationManager.Uri);
    }
}