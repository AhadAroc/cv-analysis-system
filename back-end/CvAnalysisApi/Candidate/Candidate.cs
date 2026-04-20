namespace CvAnalysisApi.Models;

public class Candidate
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string FileName { get; set; }
    public double MatchScore { get; set; }
    public string Recommendation { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}