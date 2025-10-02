using Recepten.Service.Models;

namespace Recepten.Service.Repositories;

public interface IReceptenRepository
{
    IEnumerable<Recept> GetAllRecepten();
    void Insert(Recept recept);
    void Delete(Recept recept);
    Recept? GetReceptById(long id);
    Recept GetReceptenByNaam(string deelVanNaam);
    IEnumerable<Recept> GetAllReceptenByKeuken(string keuken);
    void Update(Recept recept);
}