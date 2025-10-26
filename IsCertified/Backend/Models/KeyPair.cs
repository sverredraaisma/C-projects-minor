namespace Backend.Models;

public class KeyPair
{
    public Guid Id { get; init; }
    public required byte[] PrivateKey { get; init; }
    public required byte[] PublicKey { get; init; }
    public required DateTime CreatedOn { get; init; }
}