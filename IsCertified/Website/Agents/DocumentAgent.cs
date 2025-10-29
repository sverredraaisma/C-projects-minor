using ApiModels.Commands;
using ApiModels.Responses;
using Flurl;
using Flurl.Http;
using Website.Models.View;

namespace Website.Agents;

public class DocumentAgent(AgentUrl<DocumentAgent> agentUrl) : IDocumentAgent
{
    private readonly string _baseUrl = agentUrl.Url;
    
    public async Task AddDocumentAsync(DocumentRegistration documentRegistration)
    {
        await using var fileStream = documentRegistration.Document!.OpenReadStream();
        var response = await _baseUrl
            .AppendPathSegment("register")
            .PostMultipartAsync(request => 
                request.AddFile(nameof(AddDocumentCommand.Document), fileStream, 
                        documentRegistration.Document!.Name, 
                        documentRegistration.Document!.ContentType)
                    .AddString(nameof(AddDocumentCommand.IssuedOn), documentRegistration.IssuedOn.ToString("yyyy-MM-dd"))
                    .AddString(nameof(AddDocumentCommand.ExpiresOn), documentRegistration.ExpiresOn.ToString("yyyy-MM-dd"))
                    .AddString(nameof(AddDocumentCommand.FullName), documentRegistration.FullName));
        await response.GetStringAsync();
    }

    public Task<IEnumerable<DocumentCertificationResponse>> GetDocumentsAsync()
    {
        return _baseUrl.GetJsonAsync<IEnumerable<DocumentCertificationResponse>>();
    }

    public Task<string> GetDocumentCertificateAsync(string documentId)
    {
        return _baseUrl.AppendPathSegment(documentId).AppendPathSegment("signature").GetStringAsync();
    }
    
    public string GetMarkedDocumentUrl(string documentId)
    {
        return _baseUrl.AppendPathSegment(documentId).AppendPathSegment("watermark").ToString();
    }
    
    public string GetOfflineMarkedDocumentUrl(string documentId)
    {
        return _baseUrl.AppendPathSegment(documentId).AppendPathSegment("offlineWatermark").ToString();
    }
}