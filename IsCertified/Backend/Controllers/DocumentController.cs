using Backend.Repositories;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentController(
    IDocumentRepository documentRepository, 
    ISignatureService signatureService ) : ControllerBase
{
    
}