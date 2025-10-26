using Backend.Models;

namespace Backend.Services;

public interface ISignatureService
{
    public byte[] GenerateSignature(DocumentCertification certification, byte[] privateKey);
}