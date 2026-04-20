namespace CvAnalysisApi.Services;

public interface IEmbeddingService
{
    Task<float[]> GetEmbeddingAsync(string text);
}