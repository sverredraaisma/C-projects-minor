using CAS.Backend.DTO;
using CAS.Backend.Models;

namespace CAS.Backend.Repositories;

public interface ICursusRepository
{
    IEnumerable<CursusInstantie> GetPlannedCursussen();
    void PlanCursus(CursusInstantie cursusInstantie);
    Cursus? GetCursusByCode(string code);
}