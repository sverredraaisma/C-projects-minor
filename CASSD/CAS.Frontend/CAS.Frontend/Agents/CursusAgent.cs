using CAS.Frontend.Agents.Commands;
using CAS.Frontend.Exceptions;
using CAS.Frontend.Models;
using Flurl;
using Flurl.Http;

namespace CAS.Frontend.Agents;

public class CursusAgent(AgentUrl<CursusAgent> agentUrl) : ICursusAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public IEnumerable<CursusInstantie> GetCursusInstanties()
    {
        return _baseUrl
            .AppendPathSegment("GetCursusInstanties")
            .GetJsonAsync<IEnumerable<CursusInstantie>>()
            .Result;
    }

    public async Task<ImportResult> ImportCursussen(ImportCursussenCommand command)
    {
        try
        {
            await using var fileStream = command.File.OpenReadStream();
            var response = await _baseUrl
                .AppendPathSegment("ImportFile")
                .PostMultipartAsync(request => 
                    request.AddFile(nameof(command.File), fileStream, command.File.Name, command.File.ContentType)
                        .AddString(nameof(command.StartDate), command.StartDate.ToString("yyyy-MM-dd"))
                        .AddString(nameof(command.EndDate), command.EndDate.ToString("yyyy-MM-dd")));
            var result = await response.GetJsonAsync<ImportResult>();
            return result;
        }
        catch (FlurlHttpException e)
        {
            var error = await e.GetResponseJsonAsync<Error>();
            throw new ImportFailedException(error);
        }
    }
}