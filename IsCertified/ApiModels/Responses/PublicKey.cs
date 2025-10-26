namespace ApiModels.Responses;

public record PublicKey(
    byte[] Key, 
    DateTime CreatedOn);