using Microsoft.AspNetCore.Mvc;
using CvAnalysisApi.Services;
using CvAnalysisApi.Helpers;
using CvAnalysisApi.Models; // Ensure you created the Models folder and Candidate.cs
using Microsoft.EntityFrameworkCore;

namespace CvAnalysisApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CvUploadController : ControllerBase
{
    private readonly ICvParserService _cvParserService;
    private readonly ITextChunkerService _textChunkerService;
    private readonly IEmbeddingService _embeddingService;
    private readonly IBiasDetectionService _biasDetectionService;
    private readonly AppDbContext _context; // Database reference

    public CvUploadController(
        ICvParserService cvParserService, 
        ITextChunkerService textChunkerService,
        IEmbeddingService embeddingService,
        IBiasDetectionService biasDetectionService,
        AppDbContext context)
    {
        _cvParserService = cvParserService;
        _textChunkerService = textChunkerService;
        _embeddingService = embeddingService;
        _biasDetectionService = biasDetectionService;
        _context = context;
    }

    // GET: api/cvupload/rankings
    // Returns all saved candidates sorted by the highest score
    [HttpGet("rankings")]
    public async Task<IActionResult> GetRankedCandidates()
    {
        var candidates = await _context.Candidates
            .OrderByDescending(c => c.MatchScore)
            .ToListAsync();
        return Ok(candidates);
    }

    [HttpPost("match")]
    public async Task<IActionResult> MatchCv([FromForm] IFormFile file, [FromForm] string jobDescription)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(jobDescription)) 
                return BadRequest("Job description is required.");

            // 1. Process CV
            var extractedText = await _cvParserService.ExtractTextFromPdfAsync(file);
            var chunks = _textChunkerService.ChunkText(extractedText);
            
            // 2. Bias & Insights
            var biasReport = _biasDetectionService.AnalyzeForBias(extractedText);
            var skillDictionary = new[] { "Teaching", "Human Rights", "Governance", "C#", "React", "Python", "Management" };
            var extractedSkills = skillDictionary.Where(s => extractedText.Contains(s, StringComparison.OrdinalIgnoreCase)).ToList();

            // 3. AI Scoring
            var jobVector = await _embeddingService.GetEmbeddingAsync(jobDescription);
            var cvVector = await _embeddingService.GetEmbeddingAsync(chunks[0]);
            var rawScore = VectorMath.CalculateCosineSimilarity(cvVector, jobVector);
            var percentageScore = Math.Round((rawScore + 1) / 2 * 100, 1);

            string recommendation = percentageScore > 65.0 ? "Highly Recommended" : "Review Required";

            // 4. PERSIST TO DATABASE
            var candidate = new Candidate
            {
                Name = Path.GetFileNameWithoutExtension(file.FileName),
                FileName = file.FileName,
                MatchScore = percentageScore,
                Recommendation = recommendation
            };
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return Ok(new 
            { 
                MatchScore = $"{percentageScore}%",
                AiRecommendation = recommendation,
                BiasAnalysis = biasReport,
                ExtractedSkills = extractedSkills
            });
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal error: {ex.Message}");
        }
    }
// DELETE: api/cvupload/candidate/5
    [HttpDelete("candidate/{id}")]
    public async Task<IActionResult> DeleteCandidate(int id)
    {
        var candidate = await _context.Candidates.FindAsync(id);
        if (candidate == null) return NotFound();

        _context.Candidates.Remove(candidate);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Candidate removed from report." });
    }
    [HttpPost("feedback")]
    public IActionResult SubmitFeedback([FromBody] FeedbackDto feedback)
    {
        Console.WriteLine($"[FEEDBACK] {feedback.FileName}: { (feedback.IsAccurate ? "VALID" : "INVALID") }");
        return Ok(new { Message = "Feedback saved." });
    }

    public class FeedbackDto
    {
        public string FileName { get; set; }
        public string MatchScore { get; set; }
        public bool IsAccurate { get; set; }
    }
}