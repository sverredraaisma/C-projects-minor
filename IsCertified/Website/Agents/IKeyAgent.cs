using ApiModels.Responses;

namespace Website.Agents;

public interface IKeyAgent
{
    Task<IEnumerable<PublicKey>> GetPublicKeysAsync();
}