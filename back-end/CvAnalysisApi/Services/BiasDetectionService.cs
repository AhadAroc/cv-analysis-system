using System.Text.RegularExpressions;

namespace CvAnalysisApi.Services;

public class BiasDetectionService : IBiasDetectionService
{
    public BiasAnalysisResult AnalyzeForBias(string cvText)
    {
        var result = new BiasAnalysisResult();
        if (string.IsNullOrWhiteSpace(cvText)) return result;

        var lowerText = cvText.ToLower();

        // High-speed rule-based detection for sensitive HR categories
        if (lowerText.Contains("nationality") || lowerText.Contains("citizen") || lowerText.Contains("zambian"))
            result.FlaggedCategories.Add("Nationality / Origin");

        if (lowerText.Contains("date of birth") || lowerText.Contains("dob") || lowerText.Contains("age:") || Regex.IsMatch(lowerText, @"\b(19|20)\d{2}\b"))
            result.FlaggedCategories.Add("Age / Date of Birth");

        if (lowerText.Contains("marital status") || lowerText.Contains("married") || lowerText.Contains("single") || lowerText.Contains("divorced"))
            result.FlaggedCategories.Add("Marital Status");

        if (lowerText.Contains("religion") || lowerText.Contains("religious") || lowerText.Contains("adventist") || lowerText.Contains("muslim") || lowerText.Contains("christian"))
            result.FlaggedCategories.Add("Religion / Beliefs");

        if (lowerText.Contains("gender") || lowerText.Contains("male") || lowerText.Contains("female") || lowerText.Contains("sex:"))
            result.FlaggedCategories.Add("Gender");

        result.ContainsSensitiveInfo = result.FlaggedCategories.Any();
        
        return result;
    }
}