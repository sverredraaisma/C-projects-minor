using ApiModels.Commands;
using Backend.Models;

namespace Backend.Repositories;

public interface IDocumentRepository
{
    public IEnumerable<DocumentCertification> GetDocuments();
    public string AddDocument(AddDocumentCommand documentCommand);
    public DocumentCertification? GetDocument(string documentId);
}