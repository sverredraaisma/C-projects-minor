using BlazorReceptenPages.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorReceptenPages.Components.Forms;

public partial class IngredientForm : ComponentBase
{
    [Parameter]
    public Recept? Recept { get; set; }
    
    [SupplyParameterFromForm]
    public Ingrediënt? Ingredient { get; set; }
    
    [Parameter]
    public EventCallback<object> OnAddedIngredient { get; set; }

    protected override void OnInitialized()
    {
        Ingredient ??= new Ingrediënt();
    }

    private void Submit()
    {
        Recept ??= new Recept();
        Recept.Ingrediënten ??= new List<Ingrediënt>();
        Recept.Ingrediënten.Add(Ingredient!);
        Ingredient = new Ingrediënt();
        OnAddedIngredient.InvokeAsync();
    }
}