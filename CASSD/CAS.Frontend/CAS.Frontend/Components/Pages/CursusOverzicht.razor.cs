using System.Globalization;
using CAS.Frontend.Agents;
using CAS.Frontend.Models;
using Microsoft.AspNetCore.Components;

namespace CAS.Frontend.Components.Pages;

public partial class CursusOverzicht(ICursusAgent cursusAgent, NavigationManager navigationManager) : ComponentBase
{
    private IEnumerable<CursusInstantie> _cursusInstanties = [];
    
    [Parameter]
    public int Jaar { get; set; }
    
    [Parameter]
    public int Week { get; set; }

    protected override async Task OnParametersSetAsync()
    {
        if (Jaar == 0 || Week == 0)
        {
            var currentJaar = ISOWeek.GetYear(DateTime.Now);
            var currentWeek = ISOWeek.GetWeekOfYear(DateTime.Now);
            navigationManager.NavigateTo($"/CursusOverzicht/{currentJaar}/{currentWeek}");
            return;
        }
        
        _cursusInstanties = await cursusAgent.GetCursusInstantiesWithinWeek(Jaar, Week);
        StateHasChanged();
    }
    
    private void RedirectToOtherWeek(int week)
    {
        var weeksInYear = ISOWeek.GetWeeksInYear(Jaar);
        if (week > weeksInYear) week = weeksInYear;
        if (week < 1) week = 1;
        Week = week;
        navigationManager.NavigateTo($"/CursusOverzicht/{Jaar}/{week}");
    }
    
    private void RedirectToOtherJaar(int jaar)
    {
        if (jaar > 9999) jaar = 9999;
        if (jaar < 1) jaar = 1;
        Jaar = jaar;
        navigationManager.NavigateTo($"/CursusOverzicht/{jaar}/{Week}");
    }

    private void RedirectToNextWeek()
    {
        var currentThursday = ISOWeek.ToDateTime(Jaar, Week, DayOfWeek.Thursday);
        var nextThursday = currentThursday.AddDays(7);
        RedirectToDay(nextThursday);
    }
    private void RedirectToPreviousWeek()
    {
        var currentThursday = ISOWeek.ToDateTime(Jaar, Week, DayOfWeek.Thursday);
        var previousThursday = currentThursday.AddDays(-7);
        RedirectToDay(previousThursday);
    }
    
    private void RedirectToDay(DateTime date)
    {
        var jaar = ISOWeek.GetYear(date);
        var week = ISOWeek.GetWeekOfYear(date);
        navigationManager.NavigateTo($"/CursusOverzicht/{jaar}/{week}");
    }
}