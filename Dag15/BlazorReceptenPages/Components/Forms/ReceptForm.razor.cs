using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Models;
using BlazorReceptenPages.ViewModels.Forms;
using Microsoft.AspNetCore.Components;

namespace BlazorReceptenPages.Components.Forms;

public partial class ReceptForm(IReceptenAgent receptenAgent) : ComponentBase
{
    [SupplyParameterFromForm]
    public AddReceptForm? FormInput { get; set; }
    
    [Parameter]
    public EventCallback<object> OnAddedRecept { get; set; }

    protected override void OnInitialized()
    {
        FormInput ??= new AddReceptForm();
    }

    private void Submit()
    {
        var recept = new Recept
        {
            Naam = FormInput!.Naam!,
            Keuken = new Keuken
            {
                Naam = FormInput!.Keuken!
            }
        };
        receptenAgent.AddRecept(recept);
        FormInput = new AddReceptForm();
        OnAddedRecept.InvokeAsync();
    }
}