using DymatrixNotifier.Services;
using Xunit;

namespace DymatrixNotifier.Tests;

public class RateLimiterTests
{
    [Fact]
    public void Allow_WhenUnderLimit()
    {
        var limiter = new RateLimiterService(maxPerMinute: 3);

        Assert.True(limiter.TryAcquire()); // 1st message
        Assert.True(limiter.TryAcquire()); // 2nd message
        Assert.True(limiter.TryAcquire()); // 3rd message
    }

    [Fact]
    public void Block_WhenLimitReached()
    {
        var limiter = new RateLimiterService(maxPerMinute: 3);

        limiter.TryAcquire(); // 1st
        limiter.TryAcquire(); // 2nd
        limiter.TryAcquire(); // 3rd — limit reached

        Assert.False(limiter.TryAcquire()); // 4th — should be blocked
    }

    [Fact]
    public void CurrentCount_IsCorrect()
    {
        var limiter = new RateLimiterService(maxPerMinute: 10);

        limiter.TryAcquire();
        limiter.TryAcquire();

        Assert.Equal(2, limiter.GetCurrentCount());
    }
}