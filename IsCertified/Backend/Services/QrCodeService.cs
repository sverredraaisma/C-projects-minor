using System.Buffers.Text;
using System.Text;
using Backend.Models;
using QRCoder;

namespace Backend.Services;

public class QrCodeService(CertificationWebsite website) : IQrCodeService
{
    private string CreateSignatureUrl(DocumentCertification document, byte[]? signature)
    {
        var documentData = $"{document.Id},{document.FullName},{document.IssuedOn:yyyy-MM-dd},{document.ExpiresOn:yyyy-MM-dd}";
        var documentBytes = Encoding.UTF8.GetBytes(documentData);

        return $"{website.Url}?content={Base64Url.EncodeToString(documentBytes)}" + (signature == null ? "" : $"&signature={Base64Url.EncodeToString(signature)}");
    }

    public byte[] GenerateQrCode(DocumentCertification document, byte[]? signature)
    {
        var url = CreateSignatureUrl(document, signature);
        var qrGenerator = new QRCodeGenerator();
        var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        return new PngByteQRCode(qrCodeData).GetGraphic(20);
    }
}