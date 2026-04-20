namespace CvAnalysisApi.Services;

public class TextChunkerService : ITextChunkerService
{
    public List<string> ChunkText(string text, int maxWordsPerChunk = 100, int overlap = 20)
    {
        var chunks = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return chunks;

        // Split the raw text into individual words, removing all the weird spacing
        var words = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        
        // Loop through the words and group them into chunks with the specified overlap
        for (int i = 0; i < words.Length; i += (maxWordsPerChunk - overlap))
        {
            var chunkWords = words.Skip(i).Take(maxWordsPerChunk);
            chunks.Add(string.Join(" ", chunkWords));
            
            // Break early if we've reached the end of the words array
            if (i + maxWordsPerChunk >= words.Length)
                break;
        }

        return chunks;
    }
}