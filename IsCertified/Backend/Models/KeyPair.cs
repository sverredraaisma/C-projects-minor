namespace Backend.Models;

public class KeyPair
{
    public Guid Id { get; set; }
    public required byte[] PrivateKey { get; set; }
    public required byte[] PublicKey { get; set; }
    public required Institiute Institute { get; set; }
    public required DateTime CreatedOn { get; set; }
    public required bool IsValid { get; set; }
}