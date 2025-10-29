using Backend.Models;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas;
using iText.Layout;
using iText.Layout.Element;

namespace Backend.Services;

public class PdfWatermarkService(CertificationWebsite website) : IPdfWatermarkService
{
    public byte[] AddWatermarkToDocument(Stream document, DocumentCertification documentData, byte[] qrCode)
    {
        using var memoryStream = new MemoryStream();
        var pdfReader = new PdfReader(document);
        var pdfWriter = new PdfWriter(memoryStream);
        var pdfDocument = new PdfDocument(pdfReader, pdfWriter);
        var doc = new Document(pdfDocument);

        for (var i = 1; i <= pdfDocument.GetNumberOfPages(); i++)
        {
            var page = pdfDocument.GetPage(i);
            var pageSize = page.GetPageSize();
            var canvas = new PdfCanvas(page);
            
            // Draw watermark box
            canvas.SaveState()
                .SetStrokeColor(ColorConstants.BLACK)
                .SetFillColor(ColorConstants.WHITE)
                .SetLineWidth(0.5f)
                .Rectangle(pageSize.GetWidth() - 260, 20, 240, 100)
                .FillStroke()
                .RestoreState();

            // Add certification text
            var text = new Text($"ID: {documentData.Id}\n" + 
                                $"Name: {documentData.FullName}\n" + 
                                $"Issued: {documentData.IssuedOn}\n" + 
                                $"Expires: {documentData.ExpiresOn}\n" + 
                                $"Check if this document is valid at: \n{website.Url}");

            var paragraph = new Paragraph(text)
                .SetFontSize(8)
                .SetFixedPosition(pageSize.GetWidth() - 250, 40, 190)
                .SetPageNumber(i);

            doc.Add(paragraph);

            // Add QR code
            var qrCodeImage = ImageDataFactory.Create(qrCode);
            var image = new Image(qrCodeImage)
                .SetFixedPosition(pageSize.GetWidth() - 110, 25)
                .SetWidth(80)
                .SetHeight(80)
                .SetPageNumber(i);

            doc.Add(image);
        }

        doc.Close();
        return memoryStream.ToArray();
    }
}