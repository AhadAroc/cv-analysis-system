using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CvAnalysisApi.Services;

public class HuggingFaceEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;

    public HuggingFaceEmbeddingService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        
        var apiKey = config["HuggingFace:ApiKey"];
        if (string.IsNullOrEmpty(apiKey))
            throw new Exception("Hugging Face API Key is missing in appsettings.json!");

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<float[]> GetEmbeddingAsync(string text)
    {
        var modelUrl = "https://router.huggingface.co/hf-inference/models/BAAI/bge-small-en-v1.5";

        var requestBody = new { inputs = new[] { text } };
        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(modelUrl, content);
        
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new Exception($"Hugging Face API failed: {error}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        
        var embeddings = JsonSerializer.Deserialize<float[][]>(responseJson);
        return embeddings?[0] ?? Array.Empty<float>();
    }
}