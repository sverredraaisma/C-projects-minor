using ApiModels;
using ApiModels.Commands;
using ApiModels.Responses;
using Backend.Repositories;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentController(
    IDocumentRepository documentRepository, 
    IDocumentStorage documentStorage) : ControllerBase
{

    [HttpGet]
    public IEnumerable<DocumentCertificationResponse> GetDocuments()
    {
        return documentRepository.GetDocuments()
            .Select(d => new DocumentCertificationResponse(
                d.Id,
                d.FullName,
                d.IssuedOn,
                d.ExpiresOn,
                d.IsValid));
    }

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    public async Task<string> RegisterDocument(AddDocumentCommand documentCommand)
    {
        var id = documentRepository.AddDocument(documentCommand);
        await using var stream = documentCommand.Document.OpenReadStream();
        var fileName = $"{documentCommand.Document.FileName}-{id}.pdf";
        await documentStorage.SaveDocumentAsync(fileName, stream);
        
        return id;
    }

    [HttpGet("{documentId}")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [Produces("application/pdf")]
    public IActionResult GetDocument(string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        var fileName = $"{documentData.FileName}-{documentId}.pdf";
        using var stream = documentStorage.GetDocument(fileName);
        
        return File(stream, "application/pdf", fileName);
    }
    
    [HttpGet("{documentId}/data")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [ProducesResponseType<DocumentCertificationResponse>(StatusCodes.Status200OK, "application/json")]
    public IActionResult GetDocumentData(string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        return Ok(new DocumentCertificationResponse(
            documentData.Id,
            documentData.FullName,
            documentData.IssuedOn,
            documentData.ExpiresOn,
            documentData.IsValid));
    }
}