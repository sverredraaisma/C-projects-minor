using BlazorReceptenPages.Agents;
using BlazorReceptenPages.Models;

namespace BlazorReceptenPages.Components.Pages;

public partial class ReceptenPage(IReceptenAgent receptenAgent)
{
    private void OnAddedRecept()
    {
        StateHasChanged();
    }
    
    public IEnumerable<Recept> Recepten => receptenAgent.GetAllRecepten();
}