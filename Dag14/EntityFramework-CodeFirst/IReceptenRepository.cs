using EntityFramework_CodeFirst.Models;

namespace EntityFramework_CodeFirst;

public interface IReceptenRepository
{
    IEnumerable<Recept> GetAllRecepten();
    void Insert(Recept recept);
    void Delete(Recept recept);
}