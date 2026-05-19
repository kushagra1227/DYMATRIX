namespace DymatrixNotifier.Models;

// Ye wo data hai jo bahar se POST request mein aata hai
public class NotificationRequest
{
    public string Level { get; set; } = string.Empty;    // info, warning, error, critical
    public string Message { get; set; } = string.Empty;  // the actual error or event text
    public string Source { get; set; } = string.Empty;   // which service sent this
}