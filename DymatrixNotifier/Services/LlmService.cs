using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;

namespace DymatrixNotifier.Services;

public class LlmService : ILlmService
{
    private readonly HttpClient _http;
    private readonly string _apiKey;
    private readonly string _model;

    public LlmService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _apiKey = config["OpenAI:ApiKey"] ?? throw new Exception("OpenAI API key missing in config");
        _model = config["OpenAI:Model"] ?? "gpt-4o";
    }

    public virtual async Task<string> BuildAlertMessage(string level, string message, string source)
    {
        var prompt = $"You are a monitoring alert system. Write a short Discord alert (max 2-3 sentences). " +
                     $"Level: {level.ToUpper()}, Source: {source}, Issue: {message}. " +
                     $"Use emoji appropriate for severity. Be direct and clear.";

        var body = new
        {
            model = _model,
            max_tokens = 150,
            messages = new[]
            {
                new { role = "user", content = prompt }
            }
        };

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Add("Authorization", $"Bearer {_apiKey}");
        request.Content = JsonContent.Create(body);

        var response = await _http.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiResponse>();

         // Fall back to a basic message if the API returns nothing useful
        return result?.choices?.FirstOrDefault()?.message?.content
               ?? $"🔔 [{level.ToUpper()}] {source}: {message}";
    }
}

// Minimal models to deserialize the OpenAI response
file class OpenAiResponse
{
    public List<Choice>? choices { get; set; }
}

file class Choice
{
    public Message? message { get; set; }
}

file class Message
{
    public string? content { get; set; }
}