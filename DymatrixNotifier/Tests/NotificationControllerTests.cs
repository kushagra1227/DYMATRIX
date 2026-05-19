using DymatrixNotifier.Controllers;
using DymatrixNotifier.Models;
using DymatrixNotifier.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace DymatrixNotifier.Tests;

public class NotificationControllerTests
{
    private readonly Mock<ILlmService> _llmMock = new();
    private readonly Mock<IDiscordService> _discordMock = new();

    private NotificationController CreateController(RateLimiterService? limiter = null) =>
        new(_llmMock.Object, _discordMock.Object,
            limiter ?? new RateLimiterService(maxPerMinute: 10),
            NullLogger<NotificationController>.Instance);

    [Fact]
    public async Task Info_ShouldNot_ForwardToDiscord()
    {
        var result = await CreateController().Receive(new NotificationRequest
        {
            Level = "info",
            Message = "App started",
            Source = "AppHost"
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<NotificationResponse>(ok.Value);
        Assert.False(response.Forwarded);
    }

    [Fact]
    public async Task Warning_Should_ForwardToDiscord()
    {
        _llmMock.Setup(l => l.BuildAlertMessage(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("Warning alert");

        _discordMock.Setup(d => d.SendAlert(It.IsAny<string>()))
            .Returns(Task.CompletedTask);

        var result = await CreateController().Receive(new NotificationRequest
        {
            Level = "warning",
            Message = "DB slow",
            Source = "OrderService"
        });

        var ok = Assert.IsType<OkObjectResult>(result);
        var response = Assert.IsType<NotificationResponse>(ok.Value);
        Assert.True(response.Forwarded);
    }

    [Fact]
    public async Task EmptyMessage_Should_ReturnBadRequest()
    {
        var result = await CreateController().Receive(new NotificationRequest
        {
            Level = "error",
            Message = "",
            Source = "API"
        });

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task RateLimit_Exceeded_Should_Return429()
    {
        var limiter = new RateLimiterService(maxPerMinute: 1);
        limiter.TryAcquire();  // exhaust the limit

        var result = await CreateController(limiter).Receive(new NotificationRequest
        {
            Level = "error",
            Message = "DB down",
            Source = "DB"
        });

        var status = Assert.IsType<ObjectResult>(result);
        Assert.Equal(429, status.StatusCode);
    }
}