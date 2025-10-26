using ApiModels.Responses;
using Backend.EFMappings;
using Backend.Models;
using Backend.Services;

namespace Backend.Repositories;

public class KeyPairRepository(BackendContext context, IKeyGenService keyGenService) : IKeyPairRepository
{
    public IEnumerable<PublicKey> GetPublicKeys()
    {
        return context.KeyPairs
            .OrderByDescending(k => k.CreatedOn)
            .Select(kp => new PublicKey(kp.PublicKey, kp.CreatedOn))
            .ToList();
    }
    
    public KeyPair GetLatestKeyPair()
    {
        var latestKeyPair = context.KeyPairs.OrderByDescending(k => k.CreatedOn).FirstOrDefault();
        
        if (latestKeyPair == null)
        {
            var newKeyPair = keyGenService.GenerateKeyPair();
            AddKeyPair(newKeyPair);
            return newKeyPair;
        }
        
        return latestKeyPair;
    }
    
    public void AddKeyPair(KeyPair keyPair)
    {
        context.KeyPairs.Add(keyPair);
        context.SaveChanges();
    }
}