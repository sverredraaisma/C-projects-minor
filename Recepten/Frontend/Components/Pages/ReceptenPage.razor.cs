using Frontend.Agents;
using Frontend.Models;

namespace Frontend.Components.Pages;

public partial class ReceptenPage(IReceptenAgent receptenAgent)
{
    private void OnAddedRecept()
    {
        StateHasChanged();
    }
    
    public IEnumerable<Recept> Recepten => receptenAgent.GetAllRecepten();
}