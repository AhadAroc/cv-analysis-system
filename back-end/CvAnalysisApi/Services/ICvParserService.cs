namespace CvAnalysisApi.Services;

public interface ICvParserService
{
    Task<string> ExtractTextFromPdfAsync(IFormFile file);
}