using System.Security.Cryptography;
using ApiModels.Commands;
using ApiModels.Responses;
using Backend.Controllers;
using Backend.Models;
using Backend.Repositories;
using Backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace Backend.Test.Controllers;

public class DocumentControllerTest
{
    private readonly Mock<IDocumentRepository> _documentRepository;
    private readonly Mock<IDocumentStorage> _documentStorage;
    private readonly Mock<IKeyPairRepository> _keyPairRepository;
    private readonly Mock<IQrCodeService> _qrCodeService;
    private readonly Mock<IPdfWatermarkService> _pdfWatermarkService;
    private readonly DocumentController _controller;

    public DocumentControllerTest()
    {
        _documentRepository = new Mock<IDocumentRepository>();
        _documentStorage = new Mock<IDocumentStorage>();
        _keyPairRepository = new Mock<IKeyPairRepository>();
        _qrCodeService = new Mock<IQrCodeService>();
        _pdfWatermarkService = new Mock<IPdfWatermarkService>();

        _controller = new DocumentController(
            _documentRepository.Object,
            _documentStorage.Object,
            _keyPairRepository.Object,
            _qrCodeService.Object,
            _pdfWatermarkService.Object
        );
    }

    [Fact]
    public void GetDocuments_ReturnsAllDocuments()
    {
        // Arrange
        var documents = new List<DocumentCertification>
        {
            new()
            {
                Id = "ABC1234",
                FullName = "Test Name",
                IssuedOn = DateOnly.FromDateTime(DateTime.Now),
                ExpiresOn = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
                IsValid = true,
                FileName = "test1.pdf"
            }
        };

        _documentRepository.Setup(repo => repo.GetDocuments())
            .Returns(documents);

        // Act
        var result = _controller.GetDocuments();

        // Assert
        Assert.Single(result);
        var doc = result.First();
        Assert.Equal("ABC1234", doc.Id);
    }

    [Fact]
    public async Task RegisterDocument_ValidDocument_ReturnsId()
    {
        // Arrange
        var documentCommand = new AddDocumentCommand
        (
            "",
            DateOnly.FromDateTime(DateTime.Now),
            DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            new Mock<IFormFile>().Object
        );

        _documentRepository.Setup(repo => repo.AddDocument(documentCommand))
            .Returns("ABC1234");

        // Act
        var result = await _controller.RegisterDocument(documentCommand);

        // Assert
        Assert.Equal("ABC1234", result);
    }

    [Fact]
    public async Task GetDocument_ExistingId_ReturnsFile()
    {
        // Arrange
        var documentId = "ABC1234";
        var document = new DocumentCertification
        {
            Id = documentId,
            FileName = "test.pdf",
            FullName = "Test Name",
            IssuedOn = DateOnly.FromDateTime(DateTime.Now),
            ExpiresOn = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            IsValid = true
        };

        _documentRepository.Setup(repo => repo.GetDocument(documentId))
            .Returns(document);
        _documentStorage.Setup(storage => storage.GetDocument(It.IsAny<string>()))
            .Returns(new MemoryStream());

        // Act
        var result = await _controller.GetDocument(documentId);

        // Assert
        var fileResult = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("application/pdf", fileResult.ContentType);
    }

    [Fact]
    public async Task GetDocument_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        _documentRepository.Setup(repo => repo.GetDocument(It.IsAny<string>()))
            .Returns((DocumentCertification?)null);

        // Act
        var result = await _controller.GetDocument("ABC1234");

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task GetMarkedDocument_ExistingId_ReturnsMarkedFile()
    {
        // Arrange
        var documentId = "ABC1234";
        var document = new DocumentCertification
        {
            Id = documentId,
            FileName = "test.pdf",
            FullName = "Test Name",
            IssuedOn = DateOnly.FromDateTime(DateTime.Now),
            ExpiresOn = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            IsValid = true
        };

        _documentRepository.Setup(repo => repo.GetDocument(documentId))
            .Returns(document);
        _documentStorage.Setup(storage => storage.GetDocument(It.IsAny<string>()))
            .Returns(new MemoryStream());
        _pdfWatermarkService.Setup(service => service.AddWatermarkToDocument(
                It.IsAny<Stream>(),
                It.IsAny<DocumentCertification>(),
                It.IsAny<byte[]>()))
            .Returns([]);

        // Act
        var result = await _controller.GetMarkedDocument(documentId);

        // Assert
        var fileResult = Assert.IsType<FileContentResult>(result);
        Assert.Equal("application/pdf", fileResult.ContentType);
    }

    [Fact]
    public void GetDocumentData_ExistingId_ReturnsDocumentData()
    {
        // Arrange
        var documentId = "ABC1234";
        var document = new DocumentCertification
        {
            Id = documentId,
            FileName = "test.pdf",
            FullName = "Test Name",
            IssuedOn = DateOnly.FromDateTime(DateTime.Now),
            ExpiresOn = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            IsValid = true
        };

        _documentRepository.Setup(repo => repo.GetDocument(documentId))
            .Returns(document);

        // Act
        var result = _controller.GetDocumentData(documentId);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<DocumentCertificationResponse>(okResult.Value);
        Assert.Equal(documentId, response.Id);
    }

    [Fact]
    public void GetQrCodeDocument_ExistingId_ReturnsQrCode()
    {
        // Arrange
        var documentId = "ABC1234";
        var document = new DocumentCertification
        {
            Id = documentId,
            FileName = "test.pdf",
            FullName = "Test Name",
            IssuedOn = DateOnly.FromDateTime(DateTime.Now),
            ExpiresOn = DateOnly.FromDateTime(DateTime.Now.AddYears(1)),
            IsValid = true
        };

        using var rsa = RSA.Create(2048);
        
        _documentRepository.Setup(repo => repo.GetDocument(documentId))
            .Returns(document);
        _keyPairRepository.Setup(repo => repo.GetLatestKeyPair())
            .Returns(new KeyPair
            {
                PublicKey = rsa.ExportRSAPublicKey(),
                CreatedOn = new DateTime(2022, 1, 1),
                PrivateKey = rsa.ExportRSAPrivateKey()
            });
        _qrCodeService.Setup(service => service.GenerateQrCode(
                It.IsAny<DocumentCertification>(),
                It.IsAny<byte[]>()))
            .Returns(new byte[] { 1, 2, 3 });

        // Act
        var result = _controller.GetQrCodeDocument(documentId);

        // Assert
        var fileResult = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("application/png", fileResult.ContentType);
    }
}