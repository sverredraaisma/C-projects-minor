using Backend.Services;

namespace Backend.Test.Services;

public class DocumentStorageTest : IDisposable
{
    private readonly string _testDirectory;
    private readonly IDocumentStorage _documentStorage;

    public DocumentStorageTest()
    {
        _testDirectory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(_testDirectory);
        _documentStorage = new DocumentStorage(_testDirectory);
    }

    [Fact]
    public async Task SaveDocument_ShouldStoreFile()
    {
        // Arrange
        var documentId = "DOC1234";
        var content = new byte[] { 1, 2, 3, 4 };

        // Act
        await _documentStorage.SaveDocumentAsync(documentId, new MemoryStream(content));

        // Assert
        var filePath = Path.Combine(_testDirectory, documentId);
        Assert.True(File.Exists(filePath));
        Assert.Equal(content, await File.ReadAllBytesAsync(filePath));
    }

    [Fact]
    public async Task GetDocument_ShouldRetrieveFile()
    {
        // Arrange
        var documentId = "DOC5678";
        var content = new byte[] { 5, 6, 7, 8 };
        await File.WriteAllBytesAsync(Path.Combine(_testDirectory, documentId), content);

        // Act
        var result = _documentStorage.GetDocument(documentId);
        var resultContent = new byte[content.Length];
        await result.ReadExactlyAsync(resultContent);
        
        // Assert
        Assert.Equal(content, resultContent);
        await result.DisposeAsync();
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }
}