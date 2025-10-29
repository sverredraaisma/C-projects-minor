using ApiModels.Responses;
using Website.Models.View;

namespace Website.Agents;

public interface IDocumentAgent
{
    Task AddDocumentAsync(DocumentRegistration documentRegistration);
    Task<IEnumerable<DocumentCertificationResponse>> GetDocumentsAsync();
    Task<string> GetDocumentCertificateAsync(string documentId);
    public string GetMarkedDocumentUrl(string documentId);
    public string GetOfflineMarkedDocumentUrl(string documentId);
}