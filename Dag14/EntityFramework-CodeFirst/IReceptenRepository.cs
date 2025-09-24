using EntityFramework_CodeFirst.Models;

namespace EntityFramework_CodeFirst;

public interface IReceptenRepository
{
    IEnumerable<Recept> GetAllRecepten();
    void Insert(Recept recept);
    void Delete(Recept recept);
    Recept GetReceptenByNaam(string deelVanNaam);
    IEnumerable<Recept> GetAllReceptenByKeuken(string keuken);
    void Update(Recept recept);
}