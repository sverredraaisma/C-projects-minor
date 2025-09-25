using BlazorReceptenPages.Models;

namespace BlazorReceptenPages.Agents;

public interface IReceptenAgent
{
    IEnumerable<Recept> GetAllRecepten();
    Recept? GetReceptById(long id);
    void AddRecept(Recept recept);
}