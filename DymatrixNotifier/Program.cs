using DymatrixNotifier.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register services with their interfaces so they can be injected where needed
builder.Services.AddHttpClient<ILlmService, LlmService>();
builder.Services.AddHttpClient<IDiscordService, DiscordService>();

// Singleton so all requests share the same rate limit counter
builder.Services.AddSingleton<RateLimiterService>();

builder.Services.AddLogging();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();