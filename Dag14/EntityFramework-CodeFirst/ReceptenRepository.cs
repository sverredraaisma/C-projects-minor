using EntityFramework_CodeFirst.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFramework_CodeFirst;

public class ReceptenRepository(ReceptenContext receptenContext) : IReceptenRepository
{
    
    public IEnumerable<Recept> GetAllRecepten()
    {
        return receptenContext.Recepten
            .Include(r => r.Ingrediënten)
            .Include(r => r.Keuken);
    }

    public void Insert(Recept recept)
    {
        Keuken? keuken = receptenContext.Keukens.Where(k => recept.Keuken != null && k.Naam == recept.Keuken.Naam);
        receptenContext.Recepten.Add(recept);
        receptenContext.SaveChanges();
    }

    public void Delete(Recept recept)
    {
        receptenContext.Recepten.Remove(recept);
        receptenContext.SaveChanges();
    }
}