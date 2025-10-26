using System.Text;
using ApiModels.Commands;
using Backend.EFMappings;
using Backend.Models;

namespace Backend.Repositories;

public class DocumentRepository(BackendContext context) : IDocumentRepository
{
    private static readonly char[] Base36Chars = 
        "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ"
            .ToCharArray();

    private static readonly Random Random = new();
    
    public IEnumerable<DocumentCertification> GetDocuments()
    {
        return context.DocumentCertifications.ToList();
    }
    
    public string AddDocument(AddDocumentCommand documentCommand)
    {
        var newDocument = new DocumentCertification
        {
            ExpiresOn = documentCommand.ExpiresOn,
            FullName = documentCommand.FullName,
            IssuedOn = documentCommand.IssuedOn,
            Id = GenerateDocumentId(),
            IsValid = true,
            FileName = documentCommand.Document.FileName
        };
        
        context.DocumentCertifications.Add(newDocument);
        context.SaveChanges();
        
        return newDocument.Id;
    }

    public DocumentCertification? GetDocument(string documentId)
    {
        return context.DocumentCertifications.FirstOrDefault(d => d.Id == documentId);
    }
    
    private static string GenerateDocumentId()
    {
        var sb = new StringBuilder(7);

        for (int i=0; i<7; i++) 
            sb.Append(Base36Chars[Random.Next(36)]);

        return sb.ToString();
    }
}