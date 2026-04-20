using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using DocumentFormat.OpenXml.Packaging; // For Word
using System.Text;

namespace CvAnalysisApi.Services;

public class CvParserService : ICvParserService
{
    public async Task<string> ExtractTextFromPdfAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (extension == ".pdf")
        {
            using var stream = file.OpenReadStream();
            using var pdfReader = new PdfReader(stream);
            using var pdfDoc = new PdfDocument(pdfReader);
            var text = new StringBuilder();

            for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
            {
                text.Append(PdfTextExtractor.GetTextFromPage(pdfDoc.GetPage(i)));
            }
            return text.ToString();
        }
        else if (extension == ".docx")
        {
            using var stream = file.OpenReadStream();
            using (var wordDoc = WordprocessingDocument.Open(stream, false))
            {
                var body = wordDoc.MainDocumentPart.Document.Body;
                return body.InnerText;
            }
        }

        throw new ArgumentException("Unsupported file type. Please upload PDF or DOCX.");
    }
}