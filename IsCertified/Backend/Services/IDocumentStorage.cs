namespace Backend.Services;

public interface IDocumentStorage
{
    public Task SaveDocumentAsync(string documentId, Stream content);
    public Stream GetDocument(string documentId);
    public bool DocumentExists(string documentId);
    public void DeleteDocument(string documentId);
}