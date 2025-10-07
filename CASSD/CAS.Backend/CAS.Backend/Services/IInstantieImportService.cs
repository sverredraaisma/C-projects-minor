using CAS.Backend.DTO;

namespace CAS.Backend.Services;

public interface IInstantieImportService
{
    ImportResult ImportFile(string file, DateOnly startDatum, DateOnly eindDatum);
}