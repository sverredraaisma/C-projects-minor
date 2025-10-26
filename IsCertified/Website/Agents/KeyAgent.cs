using ApiModels.Responses;
using Flurl.Http;

namespace Website.Agents;

public class KeyAgent(AgentUrl<KeyAgent> agentUrl) : IKeyAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public Task<IEnumerable<PublicKey>> GetPublicKeysAsync()
    {
        return _baseUrl.GetJsonAsync<IEnumerable<PublicKey>>();
    }
}