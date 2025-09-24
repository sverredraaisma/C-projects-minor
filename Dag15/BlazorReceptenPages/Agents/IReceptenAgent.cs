using BlazorReceptenPages.Models;

namespace BlazorReceptenPages.Agents;

public interface IReceptenAgent
{
    IEnumerable<Recept> GetAllRecepten();
}