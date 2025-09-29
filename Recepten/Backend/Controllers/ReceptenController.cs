using Backend.Commands;
using Backend.Models;
using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("recept/[controller]")]
public class ReceptenController(IReceptenRepository receptenRepository) : ControllerBase
{
    [HttpGet("get-all")]
    public IEnumerable<Recept> GetAllRecepten()
    {
        return receptenRepository.GetAllRecepten();
    }

    [HttpPost("add-new")]
    [ProducesResponseType(StatusCodes.Status200OK)]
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

        return Ok();
    }
    
    [HttpGet("get-by-id/{id:int}")]
    [ProducesResponseType<Recept>(StatusCodes.Status200OK, "application/json")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    public IActionResult GetReceptById(int id)
    {
        var recept = receptenRepository.GetReceptById(id);
        
        if (recept == null) return NotFound(Errors.ReceptNotFound);
        
        return Ok(recept);
    }

    [HttpPost("add-ingredient-to-recept")]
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