using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Components.Pages;
using Bunit;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorReceptenPages.Test.Components.Pages;

public class ReceptenPageTest : TestContext
{
    public ReceptenPageTest()
    {
        Services.AddScoped<IReceptenAgent, ReceptenAgentFake>();
    }
    
    [Fact]
    public void ReceptenPageContainsTitleWithMijnRecepten()
    {
        var sut = RenderComponent<ReceptenPage>();

        sut.Find("h1").MarkupMatches("<h1>Mijn Recepten</h1>");
    }
    
    [Fact]
    public void ReceptenPageContainsRecepten()
    {
        var sut = RenderComponent<ReceptenPage>();
        
        Assert.Equal(2, sut.FindAll("tbody tr").Count);
    }
    
    [Fact]
    public void ReceptenPageContainsSpaghettiBolognese()
    {
        var sut = RenderComponent<ReceptenPage>();
        
        var recepten = sut.FindAll("tbody tr");
        
        Assert.Contains(recepten.Select(r => r.FirstElementChild?.InnerHtml), r => r == "Spaghetti Bolognese");
        Assert.Contains(recepten.Select(r => r.LastElementChild?.InnerHtml), r => r == "Italiaans");
    }
    
    [Fact]
    public void ReceptenPageContainsSaladeNicoise()
    {
        var sut = RenderComponent<ReceptenPage>();
        
        var recepten = sut.FindAll("tbody tr");
        
        Assert.Contains(recepten.Select(r => r.FirstElementChild?.InnerHtml), r => r == "Salade Niçoise");
        Assert.Contains(recepten.Select(r => r.LastElementChild?.InnerHtml), r => r == "Frans");
    }
}