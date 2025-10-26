using System.Security.Cryptography;
using System.Text;
using Backend.Models;

namespace Backend.Services;

public class SignatureService : ISignatureService
{
    private static string CreateSignatureContent(DocumentCertification certification)
    {
        return $"{certification.Id}{certification.FullName}{certification.IssuedOn:O}{certification.ExpiresOn:O}";
    }

    private static byte[] SignData(byte[] data, byte[] privateKey)
    {
        using var rsa = RSA.Create();
        rsa.ImportPkcs8PrivateKey(privateKey, out _);
        return rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    public byte[] GenerateSignature(DocumentCertification certification, byte[] privateKey)
    {
        var content = CreateSignatureContent(certification);
        var contentBytes = Encoding.UTF8.GetBytes(content);
        return SignData(contentBytes, privateKey);
    }
}