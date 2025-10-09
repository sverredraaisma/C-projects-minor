using CAS.Backend.Commands;
using CAS.Backend.DTO;
using CAS.Backend.Exceptions;
using CAS.Backend.Repositories;
using CAS.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace CAS.Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class CursusController(
    IInstantieImportService importService,
    ICursusRepository cursusRepository
    ) : ControllerBase
{
    [HttpGet("GetCursusInstanties")]
    public IEnumerable<CursusInstantieDto> GetAllCursusInstanties()
    {
        return cursusRepository.GetPlannedCursussenQuery().Select(ci => new CursusInstantieDto
        {
            Code = ci.Cursus.Code,
            Datum = ci.Datum,
            Duur = ci.Cursus.Duur,
            Titel = ci.Cursus.Titel
        }).ToList();
    }

    [HttpPost("GetCursusInstantiesWithinDateRange")]
    public IEnumerable<CursusInstantieDto> GetCursusInstantiesWithinDateRange([FromBody] GetCursusInstantiesWithinDateRangeCommand command)
    {
        return cursusRepository.GetPlannedCursussenQuery()
            .Where(ci => ci.Datum.AddDays(ci.Cursus.Duur - 1) >= command.StartDate && ci.Datum <= command.EndDate)
            .OrderBy(ci => ci.Datum)
            .Select(ci => new CursusInstantieDto 
                {
                    Code = ci.Cursus.Code,
                    Datum = ci.Datum,
                    Duur = ci.Cursus.Duur,
                    Titel = ci.Cursus.Titel
                })
            .ToList();
    }

    [HttpPost("ImportFile")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ImportResult>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status400BadRequest, "application/json")]
    public IActionResult ImportFile([FromForm] ImportCursussenCommand command)
    {
        try
        {
            using var stream = command.File.OpenReadStream();
            var result = importService.ImportFile(stream, command.StartDate, command.EndDate);
            return Ok(result);
        }
        catch (ImportFailedException e)
        {
            return BadRequest(Errors.ImportFailed(e));
        }
    }
}