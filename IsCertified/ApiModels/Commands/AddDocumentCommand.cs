namespace ApiModels.Commands;

public record AddDocumentCommand(
    string FullName, 
    DateOnly IssuedOn, 
    DateOnly ExpiresOn, 
    IFormFile Document);