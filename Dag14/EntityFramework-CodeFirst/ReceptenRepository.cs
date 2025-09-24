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
        if (recept.Keuken != null){
            var keuken = receptenContext.Keukens.FirstOrDefault(k => k.Naam == recept.Keuken.Naam);
            if (keuken != null) recept.Keuken = keuken;
        }
        
        receptenContext.Recepten.Add(recept);
        receptenContext.SaveChanges();
    }

    public void Delete(Recept recept)
    {
        receptenContext.Recepten.Remove(recept);
        receptenContext.SaveChanges();
    }
}