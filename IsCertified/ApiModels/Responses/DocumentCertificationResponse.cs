namespace ApiModels.Responses;

public record DocumentCertificationResponse(
    string Id, 
    string FullName, 
    DateOnly IssuedOn, 
    DateOnly ExpiresOn, 
    bool IsValid,
    string FileName);