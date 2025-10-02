using Microsoft.AspNetCore.Mvc;
using Recepten.Service.Commands;
using Recepten.Service.Models;
using Recepten.Service.Repositories;

namespace Recepten.Service.Controllers;

[Route("[controller]")]
[ApiController]
public class ReceptenController(IReceptenRepository receptenRepository) : ControllerBase
{
    [HttpGet("GetAll")]
    public IEnumerable<DTO.Recept> GetAllRecepten()
    {
        return receptenRepository.GetAllRecepten().Select(r => new DTO.Recept
        {
            ReceptNummer = r.ReceptNummer,
            Naam = r.Naam,
            Ingrediënten = r.Ingrediënten.Select(i => new DTO.Ingrediënt()
            {
                Id = i.Id,
                Eenheid = i.Eenheid,
                Naam = i.Naam,
                Hoeveelheid = i.Hoeveelheid,
                ReceptNummer = i.ReceptNummer
            }).ToList(),
            Keuken = new DTO.Keuken
            {
                Id = r.Keuken?.Id,
                Naam = r.Keuken?.Naam ?? string.Empty
            }
        }
        );
    }

    [HttpPost("AddNew")]
    [ProducesResponseType<DTO.Recept>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status400BadRequest, "application/json")]
    public IActionResult AddNewReceptCommand([FromBody] AddNewReceptCommand newReceptCommand)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var newRecept = new Recept
        {
            Keuken = new Keuken
            {
                Naam = newReceptCommand.Keuken
            },
            Naam = newReceptCommand.Naam,
        };
        
        receptenRepository.Insert(newRecept);

        return Ok(newRecept);
    }
    
    [HttpGet("GetById/{id:int}")]
    [ProducesResponseType<DTO.Recept>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    public IActionResult GetReceptById(int id)
    {
        var recept = receptenRepository.GetReceptById(id);
        
        if (recept == null) return NotFound(Errors.ReceptNotFound);
        
        return Ok(new DTO.Recept
        {
            ReceptNummer = recept.ReceptNummer,
            Naam = recept.Naam,
            Ingrediënten = recept.Ingrediënten.Select(i => new DTO.Ingrediënt()
            {
                Id = i.Id,
                Eenheid = i.Eenheid,
                Naam = i.Naam,
                Hoeveelheid = i.Hoeveelheid,
                ReceptNummer = i.ReceptNummer
            }).ToList(),
            Keuken = new DTO.Keuken
            {
                Id = recept.Keuken?.Id,
                Naam = recept.Keuken?.Naam ?? string.Empty
            }
        });
    }

    [HttpPost("AddIngredientToRecept")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<Error>(StatusCodes.Status400BadRequest, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    public IActionResult AddIngrediëntToRecept(AddIngrediëntToReceptCommand command)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var recept = receptenRepository.GetReceptById(command.ReceptNummer);
        if (recept == null) return NotFound(Errors.ReceptNotFound);

        if (command.Naam == "Ananas" && recept.Keuken?.Naam == "Italiaans")
            return BadRequest(Errors.AnanasOnItaliaanseKeuken);
        
        recept.Ingrediënten.Add(new Ingrediënt()
        {
            Eenheid = command.Eenheid, 
            Hoeveelheid = command.Hoeveelheid, 
            Naam = command.Naam
        });
        
        receptenRepository.Update(recept);
        
        return Ok();
    }
}