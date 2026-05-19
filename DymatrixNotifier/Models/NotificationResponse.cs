namespace DymatrixNotifier.Models;

// Ye hum wapas bhejte hain caller ko — hua ya nahi aur kyun
public class NotificationResponse
{
    public bool Forwarded { get; set; } //true if the alert was sent to Discord
    public string Reason { get; set; } = string.Empty; // explains why or why not
}