using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using TelegramBot.Core.OpenAi;

namespace TelegramBot.Infrastructure.OpenAi;

public class GroqService : IOpenAiRepository
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;

    public GroqService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["Groq:ApiKey"] ?? throw new InvalidOperationException("Groq API key not configured");
        _model = configuration["Groq:Model"] ?? throw new InvalidOperationException("Groq API key not configured");
        
        _httpClient.BaseAddress = new Uri("https://api.groq.com/");
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _apiKey);
    }
    public async Task<string> GetResponseAsync(string message, string languageCode)
    {
        var systemPrompt = GetSystemPromptForLanguage(languageCode);
        
        var requestBody = new
        {
            messages = new[]
            {
                new { role = "system", content = systemPrompt },
                new { role = "user", content = message }
            },
            model = _model,
            temperature = 0.7,
            max_tokens = 1024
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("openai/v1/chat/completions", content);
        
        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"Groq API request failed: {response.StatusCode}. Error: {errorContent}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();
        var responseObject = JsonSerializer.Deserialize<JsonElement>(responseJson);

        return responseObject
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString() ?? "Sorry, I couldn't generate a response.";
    }
    private string GetSystemPromptForLanguage(string languageCode)
    {
        return languageCode switch
        {
            "uk" => "Ти корисний асистент. Відповідай українською мовою, будь ввічливим та корисним.",
            "es" => "Eres un asistente útil. Responde en español, sé cortés y útil.",
            _ => "You are a helpful assistant. Respond in English, be polite and helpful."
        };
    }
}