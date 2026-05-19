namespace DymatrixNotifier.Models;

// Ye wo data hai jo bahar se POST request mein aata hai
public class NotificationRequest
{
    public string Level { get; set; } = string.Empty;    // info, warning, error, critical
    public string Message { get; set; } = string.Empty;  // actual error text
    public string Source { get; set; } = string.Empty;   // kis service se aaya
}