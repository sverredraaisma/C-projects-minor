using System.Security.Cryptography;
using System.Text;

namespace SignatureGeneration;

public class SignatureService
{
    private static string CreateSignatureContent(SignatureContent certification)
    {
        return $"{certification.Id}{certification.FullName}{certification.IssuedOn:O}{certification.ExpiresOn:O}";
    }

    private static byte[] SignData(byte[] data, byte[] privateKey)
    {
        using var rsa = RSA.Create();
        rsa.ImportPkcs8PrivateKey(privateKey, out _);
        return rsa.SignData(data, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    public static byte[] GenerateSignature(SignatureContent certification, byte[] privateKey)
    {
        var content = CreateSignatureContent(certification);
        var contentBytes = Encoding.UTF8.GetBytes(content);
        return SignData(contentBytes, privateKey);
    }
    
    private static bool VerifySignatureData(byte[] data, byte[] signature, byte[] publicKey)
    {
        using var rsa = RSA.Create();
        rsa.ImportSubjectPublicKeyInfo(publicKey, out _);
        return rsa.VerifyData(data, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
    }

    public static bool VerifySignature(SignatureContent certification, byte[] signature, byte[] publicKey)
    {
        var content = CreateSignatureContent(certification);
        var contentBytes = Encoding.UTF8.GetBytes(content);
        return VerifySignatureData(contentBytes, signature, publicKey);
    }
}