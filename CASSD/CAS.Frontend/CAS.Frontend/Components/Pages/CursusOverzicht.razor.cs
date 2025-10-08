using System.Globalization;
using CAS.Frontend.Agents;
using CAS.Frontend.Models;
using Microsoft.AspNetCore.Components;

namespace CAS.Frontend.Components.Pages;

public partial class CursusOverzicht(ICursusAgent cursusAgent) : ComponentBase
{
    private IEnumerable<CursusInstantie> _cursusInstanties = [];
    
    [Parameter]
    public int? Jaar { get; set; }
    
    [Parameter]
    public int? Week { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        Jaar ??= DateTime.Now.Year;
        Week ??= ISOWeek.GetWeekOfYear(DateTime.Now);
        
        _cursusInstanties = await cursusAgent.GetCursusInstantiesWithinWeek(Jaar.Value, Week.Value);
        StateHasChanged();
    }
}