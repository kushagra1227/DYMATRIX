namespace DymatrixNotifier.Services;

public interface ILlmService
{
    Task<string> BuildAlertMessage(string level, string message, string source);
}

public interface IDiscordService
{
    Task SendAlert(string message);
}