using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Components.Pages;
using Bunit;
using Bunit.TestDoubles;
using Microsoft.Extensions.DependencyInjection;

namespace BlazorReceptenPages.Test.Components.Pages;

public class ReceptDetailTest : TestContext
{
    public ReceptDetailTest()
    {
        Services.AddScoped<IReceptenAgent, ReceptenAgentFake>();
    }

    [Fact]
    public void ReceptDetailContainsTitleOfRecept()
    {
        var sut = RenderComponent<ReceptDetail>( parameters => 
        {
            parameters.Add(p => p.Id, 1001);
            parameters.Add(p => p.Title, "Spaghetti Bolognese");
        });
        
        sut.Find("h1").MarkupMatches("<h1>Recept voor Spaghetti Bolognese</h1>");
    }

    [Fact]
    public void ReceptRedirectsToFullUrl()
    {
        var sut = RenderComponent<ReceptDetail>( parameters => 
        {
            parameters.Add(p => p.Id, 1001);
        });
        
        var navMan = Services.GetRequiredService<FakeNavigationManager>();
        Assert.Equal("/recept/1001/Spaghetti Bolognese", navMan.History.First().Uri);
    }
}