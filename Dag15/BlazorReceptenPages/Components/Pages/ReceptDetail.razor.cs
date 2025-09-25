using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorReceptenPages.Components.Pages;

public partial class ReceptDetail(IReceptenAgent receptenAgent, NavigationManager navigation) : ComponentBase
{
    [Parameter]
    public int Id { get; set; }
    
    public Recept? Recept { get; set; }
    
    [Parameter]
    public string? Title { get; set; }

    protected override void OnParametersSet()
    {
        Recept = receptenAgent.GetReceptById(Id);
        if (Title == null && Recept != null)
        {
            navigation.NavigateTo($"/recept/{Id}/{Recept.Naam.Replace(' ', '-')}");
        }
    }

    private void ReturnToRecepten()
    {
        navigation.NavigateTo("/recepten");
    }
    
    private void IngredientWasAdded()
    {
        StateHasChanged();
    }
}