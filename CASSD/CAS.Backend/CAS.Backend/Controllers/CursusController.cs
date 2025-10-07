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
    public IEnumerable<CursusInstantieDTO> GetAllCursusInstanties()
    {
        return cursusRepository.GetPlannedCursussenQuery().Select(ci => new CursusInstantieDTO
        {
            Code = ci.Cursus.Code,
            Datum = ci.Datum,
            Duur = ci.Cursus.Duur,
            Titel = ci.Cursus.Titel
        }).ToList();
    }

    [HttpPost("ImportFile")]
    [ProducesResponseType<ImportResult>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status400BadRequest, "application/json")]
    public IActionResult ImportFile(ImportCursussenCommand command)
    {
        try
        {
            var result = importService.ImportFile(command.File, command.StartDate, command.EndDate);
            return Ok(result);
        }
        catch (ImportFailedException e)
        {
            return BadRequest(Errors.ImportFailed(e));
        }
    }
}