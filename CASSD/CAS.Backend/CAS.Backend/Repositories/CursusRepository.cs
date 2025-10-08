using CAS.Backend.DTO;
using CAS.Backend.EFMappings;
using CAS.Backend.Models;
using Microsoft.EntityFrameworkCore;

namespace CAS.Backend.Repositories;

public class CursusRepository(CasContext casContext) : ICursusRepository
{
    public IEnumerable<CursusInstantie> GetPlannedCursussen()
    {
        return casContext.CursusInstanties.Include(ci => ci.Cursus).ToList();
    }

    public IQueryable<CursusInstantie> GetPlannedCursussenQuery()
    {
        return casContext.CursusInstanties.Include(ci => ci.Cursus);
    }

    public void PlanCursus(CursusInstantie cursusInstantie)
    {
        var existingCursus = GetCursusByCode(cursusInstantie.Cursus.Code);
        
        if (existingCursus != null)
        {
            cursusInstantie.Cursus = existingCursus;

            if (
                casContext.CursusInstanties.FirstOrDefault(ci =>
                    ci.Cursus == existingCursus && ci.Datum == cursusInstantie.Datum
                ) != null
            ) return;
        }

        casContext.CursusInstanties.Add(cursusInstantie);
        casContext.SaveChanges();
    }

    public Cursus? GetCursusByCode(string code)
    {
        return casContext.Cursussen.Include(c => c.CursusInstanties).FirstOrDefault(c => c.Code == code);
    }
}