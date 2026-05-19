# DymatrixNotifier

A simple HTTP service that receives application notifications and forwards critical ones to Discord. Built in C# with .NET 10.

## What it does

When a service or application sends a notification to this app, it checks the severity level. If the level is `warning`, `error`, or `critical`, it uses OpenAI to write a clear alert message and sends it to a Discord channel. Lower levels like `info` are ignored. A rate limit ensures Discord does not get flooded — max 10 messages per minute.

## Project Structure

```
DymatrixNotifier/
├── Controllers/
│   └── NotificationController.cs       # Handles incoming HTTP requests
├── Models/
│   ├── NotificationRequest.cs          # Shape of incoming data
│   └── NotificationResponse.cs         # Shape of response sent back
├── Services/
│   ├── INotificationServices.cs        # Interfaces for LLM and Discord
│   ├── LlmService.cs                   # Calls OpenAI to generate alert text
│   ├── DiscordService.cs               # Sends message to Discord webhook
│   └── RateLimiterService.cs           # Limits to 10 messages per minute
├── Tests/
│   ├── RateLimiterTests.cs             # Tests for rate limiting logic
│   └── NotificationControllerTests.cs  # Tests for controller behaviour
├── Program.cs                          # App startup and service registration
└── appsettings.json                    # API keys and configuration
```

## Prerequisites

- .NET 10 SDK → https://dotnet.microsoft.com/download
- An OpenAI API key → https://platform.openai.com
- A Discord server where you can create a webhook

## Configuration

Open `appsettings.json` and fill in your keys before running:

```json
{
  "OpenAI": {
    "ApiKey": "your-openai-api-key",
    "Model": "gpt-4o"
  },
  "Discord": {
    "WebhookUrl": "your-discord-webhook-url"
  }
}
```

**How to get a Discord webhook URL:**
1. Open Discord and go to your server
2. Server Settings → Integrations → Webhooks
3. Click New Webhook, choose a channel, copy the URL

## Running the app

```
dotnet run
```

The app starts on `https://localhost:5001` by default.

## API Reference

### POST /notification

Send a notification to the service.

**Request body:**

```json
{
  "level": "warning",
  "message": "Database connection pool exhausted",
  "source": "OrderService"
}
```

**Level behaviour:**

| Level    | Forwarded to Discord |
|----------|----------------------|
| info     | No                   |
| debug    | No                   |
| warning  | Yes                  |
| error    | Yes                  |
| critical | Yes                  |

**Responses:**

Forwarded successfully:
```json
{
  "forwarded": true,
  "reason": "Alert successfully forwarded to Discord."
}
```

Not forwarded (low severity):
```json
{
  "forwarded": false,
  "reason": "Level 'info' does not need forwarding."
}
```

Rate limit hit:
```json
{
  "forwarded": false,
  "reason": "Too many alerts. Max 10 per minute allowed."
}
```

## Running tests

```
dotnet test
```

All 7 tests should pass:

```
Test summary: total: 7, failed: 0, succeeded: 7
```

Tests cover rate limiting, level filtering, bad request handling, and the 429 response when the rate limit is exceeded.
