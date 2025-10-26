namespace SignatureGeneration;

public record SignatureContent(
    string Id, 
    string FullName, 
    DateOnly IssuedOn, 
    DateOnly ExpiresOn);