using Flurl;
using Flurl.Http;
using BlazorReceptenPages.Models;

namespace BlazorReceptenPages.Agents;

public class ReceptenAgent(AgentUrl<ReceptenAgent> agentUrl) : IReceptenAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public IEnumerable<Recept> GetAllRecepten()
    {
        return _baseUrl
            .AppendPathSegment("GetAll")
            .GetJsonAsync<IEnumerable<Recept>>()
            .Result;
    }

    public Recept? GetReceptById(long id)
    {
        try
        {
            return _baseUrl
                .AppendPathSegment("GetById")
                .AppendPathSegment(id)
                .GetJsonAsync<Recept>()
                .Result;
        }
        catch (FlurlHttpException)
        {
            return null;
        }
    }

    public void AddRecept(Recept recept)
    {
        try
        {
            var result = _baseUrl
                .AppendPathSegment("AddNew")
                .PostJsonAsync(new AddReceptCommand(recept.Naam, recept.Keuken?.Naam ?? "")).Result;

            recept.Id = result.GetJsonAsync<Recept>().Result.Id;
        }
        catch (FlurlHttpException ex)
        {
            var error = ex.GetResponseJsonAsync<Error>().Result;
            throw new InvalidReceptException(error);
        }
    }
}

file record AddReceptCommand(string Naam, string Keuken);