namespace CvAnalysisApi.Services;

public class BiasAnalysisResult
{
    public bool ContainsSensitiveInfo { get; set; }
    public List<string> FlaggedCategories { get; set; } = new();
}

public interface IBiasDetectionService
{
    BiasAnalysisResult AnalyzeForBias(string cvText);
}