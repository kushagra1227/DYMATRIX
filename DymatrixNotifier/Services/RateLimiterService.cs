namespace DymatrixNotifier.Services;

// Tracks outgoing Discord messages and enforces a max of 10 per minute.
// Uses a sliding window so the limit resets naturally over time.
public class RateLimiterService
{
    private readonly int _maxPerMinute;
    private readonly Queue<DateTime> _sentTimes = new();
    private readonly object _lock = new();

    public RateLimiterService(int maxPerMinute = 10)
    {
        _maxPerMinute = maxPerMinute;
    }

    // Returns true if sending is allowed, false if the limit has been reached.
    public bool TryAcquire()
    {
        lock (_lock)
        {
            var now = DateTime.UtcNow;
            var oneMinuteAgo = now.AddMinutes(-1);

            // Drop timestamps that fall outside the current window
            while (_sentTimes.Count > 0 && _sentTimes.Peek() < oneMinuteAgo)
                _sentTimes.Dequeue();

            if (_sentTimes.Count >= _maxPerMinute)
                return false;

            _sentTimes.Enqueue(now);
            return true;
        }
    }

    // Returns how many messages have been sent in the last 60 seconds.
    public int GetCurrentCount()
    {
        lock (_lock)
        {
            var oneMinuteAgo = DateTime.UtcNow.AddMinutes(-1);
            return _sentTimes.Count(t => t >= oneMinuteAgo);
        }
    }
}