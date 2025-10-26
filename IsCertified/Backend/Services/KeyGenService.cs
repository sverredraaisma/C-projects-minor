using Backend.Models;
using System.Security.Cryptography;

namespace Backend.Services;

public class KeyGenService : IKeyGenService
{
    public KeyPair GenerateKeyPair()
    {
        using var rsa = RSA.Create(2048);
        return new KeyPair
        {
            PublicKey = rsa.ExportRSAPublicKey(),
            PrivateKey = rsa.ExportRSAPrivateKey(),
            CreatedOn = DateTime.UtcNow,
            IsValid = true
        };
    }
}