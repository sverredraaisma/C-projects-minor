using CAS.Frontend.Agents.Commands;
using CAS.Frontend.Models;

namespace CAS.Frontend.Agents;

public interface ICursusAgent
{
    IEnumerable<CursusInstantie> GetCursusInstanties();
    Task<ImportResult> ImportCursussen(ImportCursussenCommand command);
    Task<IEnumerable<CursusInstantie>> GetCursusInstantiesWithinWeek(int year, int weekNumber);

}