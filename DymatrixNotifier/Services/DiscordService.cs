using System.Net.Http.Json;

namespace DymatrixNotifier.Services;

public class DiscordService : IDiscordService
{
    private readonly HttpClient _http;
    private readonly string _webhookUrl;

    public DiscordService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _webhookUrl = config["Discord:WebhookUrl"] 
            ?? throw new Exception("Discord webhook URL missing in config");
    }

    public virtual async Task SendAlert(string message)
    {
        // Discord webhooks expect a simple JSON body with a content field
        var payload = new { content = message };
        
        var response = await _http.PostAsJsonAsync(_webhookUrl, payload);
        response.EnsureSuccessStatusCode();
    }
}