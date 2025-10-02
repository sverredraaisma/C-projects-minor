using Microsoft.EntityFrameworkCore;
using Recepten.Service.EFMappings;
using Recepten.Service.Models;

namespace Recepten.Service.Repositories;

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
        if (recept.Keuken != null)
        {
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

    public Recept? GetReceptById(long id)
    {
        return receptenContext.Recepten
            .Include(r => r.Keuken)
            .Include(r => r.Ingrediënten)
            .FirstOrDefault(r => r.ReceptNummer == id);
    }

    public Recept GetReceptenByNaam(string deelVanNaam)
    {
        return receptenContext.Recepten
            .Include(r => r.Keuken)
            .Include(r => r.Ingrediënten)
            .First(r => r.Naam.Contains(deelVanNaam));
    }

    public IEnumerable<Recept> GetAllReceptenByKeuken(string keuken)
    {
        return receptenContext.Recepten
            .Include(r => r.Keuken)
            .Include(r => r.Ingrediënten)
            .Where(r => r.Keuken != null && r.Keuken.Naam == keuken);
    }

    public void Update(Recept recept)
    {
        var existingRecept = receptenContext.Recepten.Find(recept.ReceptNummer);
        if (existingRecept == null)
        {
            Insert(recept);
            return;
        }
        
        receptenContext.Entry(existingRecept).CurrentValues.SetValues(recept);
        receptenContext.SaveChanges();
    }
}