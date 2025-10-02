using System.Text;
using Recepten.Service.Commands;
using Recepten.Service.Controllers;
using Recepten.Service.Models;
using Recepten.Service.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Recepten.Service.Test.Controllers;

public class ReceptenControllerTest
{
    private readonly Mock<IReceptenRepository> _receptenRepository;
    private readonly ReceptenController _receptenController;
    
    public ReceptenControllerTest()
    {
        _receptenRepository = new Mock<IReceptenRepository>();
        _receptenController = new ReceptenController(_receptenRepository.Object);
    }

    [Fact]
    public void GetAllRecepten_ReturnsIEnumerableOfRepository()
    {
        _receptenRepository.Setup(x => x.GetAllRecepten()).Returns(new List<Recept>());
        
        var actual = _receptenController.GetAllRecepten();
        
        Assert.Empty(actual);
    }

    [Fact]
    public void AddNewReceptCommand_ReturnsBadRequestIfModelStateIsInvalid()
    {
        var toLongNameForKeuken = new StringBuilder().Append('a', 51).ToString();
        var command = new AddNewReceptCommand("Pizza", toLongNameForKeuken);
        
        _receptenController.ModelState.AddModelError("Keuken", "Keuken is te lang");

        var result = _receptenController.AddNewReceptCommand(command);
        
        Assert.IsType<BadRequestObjectResult>(result);
    }
    
    [Fact]
    public void AddNewReceptCommand_ReturnsOkIfReceptNameAndKeukenNameAreValid()
    {
        var command = new AddNewReceptCommand("Pizza", "Keuken");
        
        _receptenRepository.Setup(r => r.Update(It.IsAny<Recept>())).Callback<Recept>(r => r.ReceptNummer = 1);
        
        var result = _receptenController.AddNewReceptCommand(command);
        
        Assert.IsType<OkObjectResult>(result);
    }
    
    [Fact]
    public void AddNewReceptCommand_AddsRecept()
    {
        var command = new AddNewReceptCommand("Pizza", "Keuken");
        
        _receptenRepository.Setup(r => r.Insert(It.IsAny<Recept>())).Callback<Recept>(r => r.ReceptNummer = 1);
        _receptenController.AddNewReceptCommand(command);
        
        _receptenRepository.Verify(x => x.Insert(
            It.Is<Recept>(r => 
                    r.Naam == "Pizza" && 
                    r.Keuken != null && 
                    r.Keuken.Naam == "Keuken"
                )
            )
        );
    }
    
    [Fact]
    public void GetReceptById_GetsCorrectId()
    {
        _receptenController.GetReceptById(1);
        
        _receptenRepository.Verify(x => x.GetReceptById(1));
    }

    [Fact]
    public void GetReceptById_ReturnsOkWithReceptIfReceptExists()
    {
        var recept = new Recept();
        recept.Ingrediënten = new List<Ingrediënt>();
        _receptenRepository.Setup(x => x.GetReceptById(It.IsAny<long>())).Returns(recept);
        
        var result = _receptenController.GetReceptById(1);
        
        Assert.IsType<OkObjectResult>(result);
        var body = ((OkObjectResult) result).Value;
        Assert.IsType<DTO.Recept>(body);
        Assert.Equal(recept.Naam, ((DTO.Recept)body).Naam);
    }

    [Fact]
    public void GetReceptById_ReturnsNotFoundErrorIfReceptDoesNotExist()
    {
        _receptenRepository.Setup(x => x.GetReceptById(It.IsAny<long>())).Returns((Recept?) null);
        
        var result = _receptenController.GetReceptById(1);
        
        Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equivalent(Errors.ReceptNotFound, ((NotFoundObjectResult) result).Value);
    }
    
    [Fact]
    public void AddIngrediëntToRecept_ReturnsBadRequestIfModelStateIsInvalid()
    {
        var command = new AddIngrediëntToReceptCommand("pizza", "hele", null, 0 );
        _receptenController.ModelState.AddModelError("Naam", "Naam is te lang");

        var result = _receptenController.AddIngrediëntToRecept(command);
        
        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public void AddIngrediëntToRecept_ReturnsNotFoundIfReceptIsNotFound()
    {
        var command = new AddIngrediëntToReceptCommand(
            "pizza",
            "hele",
            null,
            0);
        _receptenRepository.Setup(x => x.GetReceptById(It.IsAny<long>())).Returns((Recept?) null);
        
        var result = _receptenController.AddIngrediëntToRecept(command);
        
        Assert.IsType<NotFoundObjectResult>(result);
        Assert.Equivalent(Errors.ReceptNotFound, ((NotFoundObjectResult) result).Value);
        _receptenRepository.Verify(x => x.GetReceptById(0));
    }

    [Fact]
    public void AddIngrediëntToRecept_ReturnsBadRequestIfAnanasIsAddedToItaliaansKeuken()
    {
        var command = new AddIngrediëntToReceptCommand(
            "Ananas",
            "hele",
            null,
            0);
        var recept = new Recept
        {
            Keuken = new Keuken { Naam = "Italiaans" }
        };
        _receptenRepository.Setup(x => x.GetReceptById(It.IsAny<long>())).Returns(recept);
        
        var result = _receptenController.AddIngrediëntToRecept(command);
        
        Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equivalent(Errors.AnanasOnItaliaanseKeuken, ((BadRequestObjectResult) result).Value);
    }
    
    [Fact]
    public void AddIngrediëntToRecept_AddsIngredientToReceptUpdatesAndReturnsOk()
    {
        var command = new AddIngrediëntToReceptCommand(
            "Ananas",
            "hele",
            null,
            0);
        var recept = new Recept
        {
            Ingrediënten = new List<Ingrediënt>(),
            Keuken = new Keuken { Naam = "Hollands" }
        };
        _receptenRepository.Setup(x => x.GetReceptById(It.IsAny<long>())).Returns(recept);
        
        var result = _receptenController.AddIngrediëntToRecept(command);
        
        _receptenRepository.Verify(x => x.Update(recept));
        
        Assert.IsType<OkResult>(result);
        Assert.Contains(recept.Ingrediënten, i => i is { Naam: "Ananas", Eenheid: "hele", Hoeveelheid: null });
    }
}