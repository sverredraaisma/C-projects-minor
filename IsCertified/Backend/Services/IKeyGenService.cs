using Backend.Models;

namespace Backend.Services;

public interface IKeyGenService
{
    public KeyPair GenerateKeyPair(Institiute institute);
}