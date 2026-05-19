using DymatrixNotifier.Models;
using DymatrixNotifier.Services;
using Microsoft.AspNetCore.Mvc;

namespace DymatrixNotifier.Controllers;

[ApiController]
[Route("notification")]
public class NotificationController : ControllerBase
{
    // Only these levels trigger a Discord alert
    private static readonly HashSet<string> alertLevels = 
        new(StringComparer.OrdinalIgnoreCase) { "warning", "error", "critical" };

    private readonly ILlmService _llmService;
    private readonly IDiscordService _discordService;
    private readonly RateLimiterService _rateLimiter;
    private readonly ILogger<NotificationController> _logger;

    public NotificationController(
        ILlmService llmService,
        IDiscordService discordService,
        RateLimiterService rateLimiter,
        ILogger<NotificationController> logger)
    {
        _llmService = llmService;
        _discordService = discordService;
        _rateLimiter = rateLimiter;
        _logger = logger;
    }

    [HttpPost]
    public async Task<IActionResult> Receive([FromBody] NotificationRequest request)
    {
        // Basic validation
        if (string.IsNullOrWhiteSpace(request.Level) || 
            string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new NotificationResponse 
            { 
                Forwarded = false, 
                Reason = "Level and Message fields are required." 
            });
        }

        _logger.LogInformation("Notification received. Level={Level}, Source={Source}", 
            request.Level, request.Source);

        // Skip forwarding for low severity levels
        if (!alertLevels.Contains(request.Level))
        {
            return Ok(new NotificationResponse 
            { 
                Forwarded = false, 
                Reason = $"Level '{request.Level}' does not need forwarding." 
            });
        }

        // Stop here if the rate limit has been reached
        if (!_rateLimiter.TryAcquire())
        {
            _logger.LogWarning("Rate limit hit. Message from {Source} dropped.", request.Source);
            return StatusCode(429, new NotificationResponse 
            { 
                Forwarded = false, 
                Reason = "Too many alerts. Max 10 per minute allowed." 
            });
        }

        var alertMessage = await _llmService.BuildAlertMessage(
            request.Level, request.Message, request.Source);

        await _discordService.SendAlert(alertMessage);

        _logger.LogInformation("Alert forwarded to Discord. Source={Source}", request.Source);

        return Ok(new NotificationResponse 
        { 
            Forwarded = true, 
            Reason = "Alert successfully forwarded to Discord." 
        });
    }
}