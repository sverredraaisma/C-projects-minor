using Frontend.Models;

namespace Frontend.Agents;

public interface IReceptenAgent
{
    IEnumerable<Recept> GetAllRecepten();
    Recept? GetReceptById(long id);
    void AddRecept(Recept recept);
}