using Backend.Models;

namespace Backend.Services;

public interface IPdfWatermarkService
{
    public byte[] AddWatermarkToDocument(
        Stream document, 
        DocumentCertification documentData, 
        byte[] qrCode);
}