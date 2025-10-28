using System.Buffers.Text;
using ApiModels;
using ApiModels.Commands;
using ApiModels.Responses;
using Backend.Repositories;
using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using SignatureGeneration;

namespace Backend.Controllers;

[ApiController]
[Route("[controller]")]
public class DocumentController(
    IDocumentRepository documentRepository, 
    IDocumentStorage documentStorage,
    IKeyPairRepository keyPairRepository,
    IQrCodeService qrCodeService) : ControllerBase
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
                d.IsValid,
                d.FileName));
    }

    [HttpPost("register")]
    [Consumes("multipart/form-data")]
    public async Task<string> RegisterDocument([FromForm] AddDocumentCommand documentCommand)
    {
        var id = documentRepository.AddDocument(documentCommand);
        await using var stream = documentCommand.Document.OpenReadStream();
        var fileName = $"{id}-{documentCommand.Document.FileName}.pdf";
        await documentStorage.SaveDocumentAsync(fileName, stream);
        
        return id;
    }

    [HttpGet("{documentId}")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [ProducesResponseType<FileResult>(StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> GetDocument([FromRoute] string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        var fileName = $"{documentId}-{documentData.FileName}";
        await using var stream = documentStorage.GetDocument(fileName);
        
        var memStream = new MemoryStream();
        await stream.CopyToAsync(memStream);
        memStream.Position = 0;
        
        return File(memStream, "application/pdf", fileName);
    }
    
    [HttpGet("{documentId}/data")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [ProducesResponseType<DocumentCertificationResponse>(StatusCodes.Status200OK, "application/json")]
    public IActionResult GetDocumentData([FromRoute] string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        return Ok(new DocumentCertificationResponse(
            documentData.Id,
            documentData.FullName,
            documentData.IssuedOn,
            documentData.ExpiresOn,
            documentData.IsValid,
            documentData.FileName));
    }
    
    [HttpGet("{documentId}/signature")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [ProducesResponseType<string>(StatusCodes.Status200OK, "application/json")]
    public IActionResult GetSignatureDocument([FromRoute] string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        var latestKeyPair = keyPairRepository.GetLatestKeyPair();

        var signature = SignatureService.GenerateSignature(
            new SignatureContent(documentData.Id, documentData.FullName, documentData.IssuedOn, documentData.ExpiresOn),
            latestKeyPair.PrivateKey);
        
        return Ok(Base64Url.EncodeToString(signature));
    }

    [HttpGet("{documentId}/qrcode")]
    [ProducesResponseType<Error>(StatusCodes.Status404NotFound, "application/json")]
    [ProducesResponseType<FileResult>(StatusCodes.Status200OK, "application/png")]
    public IActionResult GetQrCodeDocument([FromRoute] string documentId)
    {
        documentId = documentId.ToUpper();
        
        var documentData = documentRepository.GetDocument(documentId);
        if (documentData == null) return NotFound(Errors.DocumentNotFound);
        
        var latestKeyPair = keyPairRepository.GetLatestKeyPair();

        var signature = SignatureService.GenerateSignature(
            new SignatureContent(documentData.Id, documentData.FullName, documentData.IssuedOn, documentData.ExpiresOn),
            latestKeyPair.PrivateKey);
        
        var memStream = new MemoryStream(qrCodeService.GenerateQrCode(documentData, signature));
        
        return File(memStream, "application/png", documentId + "-qr.png");
    }
}