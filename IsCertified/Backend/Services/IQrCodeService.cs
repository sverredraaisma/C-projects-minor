using Backend.Models;

namespace Backend.Services;

public interface IQrCodeService
{
    byte[] GenerateQrCode(DocumentCertification document, byte[]? signature);
}