namespace DymatrixNotifier.Models;

// Ye hum wapas bhejte hain caller ko — hua ya nahi aur kyun
public class NotificationResponse
{
    public bool Forwarded { get; set; }
    public string Reason { get; set; } = string.Empty;
}