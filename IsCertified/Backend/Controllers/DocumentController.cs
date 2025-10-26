using Backend.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentController(
    IDocumentRepository documentRepository) : ControllerBase
{
    
}