namespace CvAnalysisApi.Services;

public interface ITextChunkerService
{
    List<string> ChunkText(string text, int maxWordsPerChunk = 100, int overlap = 20);
}