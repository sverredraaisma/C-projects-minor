using ApiModels.Responses;
using Backend.Models;

namespace Backend.Repositories;

public interface IKeyPairRepository
{
    public IEnumerable<PublicKey> GetPublicKeys();
    public KeyPair GetLatestKeyPair();
    public void AddKeyPair(KeyPair keyPair);
}