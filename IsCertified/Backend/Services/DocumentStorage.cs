namespace Backend.Services;

public class DocumentStorage : IDocumentStorage
{
    private readonly string _storagePath;

    public DocumentStorage(IConfiguration configuration)
    {
        _storagePath = configuration["Storage:DocumentPath"] 
            ?? throw new ArgumentNullException(nameof(configuration));

        if (!Directory.Exists(_storagePath))
        {
            Directory.CreateDirectory(_storagePath);
        }
    }

    public async Task SaveDocumentAsync(string documentId, Stream content)
    {
        var filePath = Path.Combine(_storagePath, documentId);
        await using var fileStream = File.Create(filePath);
        await content.CopyToAsync(fileStream);
    }

    public Stream GetDocument(string documentId)
    {
        var filePath = Path.Combine(_storagePath, documentId);
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Document {documentId} not found");
        }
        return File.OpenRead(filePath);
    }

    public bool DocumentExists(string documentId)
    {
        var filePath = Path.Combine(_storagePath, documentId);
        return File.Exists(filePath);
    }

    public void DeleteDocument(string documentId)
    {
        var filePath = Path.Combine(_storagePath, documentId);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
    }
}