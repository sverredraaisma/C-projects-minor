using CAS.Backend.DTO;

namespace CAS.Backend.Services;

public interface IInstantieImportService
{
    ImportResult ImportFile(Stream file, DateOnly startDatum, DateOnly eindDatum);
}