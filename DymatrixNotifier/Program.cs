using DymatrixNotifier.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers register karo
builder.Services.AddControllers();

// Interface ke saath services register karo
// HttpClient automatically inject hoga constructor mein
builder.Services.AddHttpClient<ILlmService, LlmService>();
builder.Services.AddHttpClient<IDiscordService, DiscordService>();

// RateLimiter singleton hoga — poori app mein ek hi instance
// taaki sab requests ek hi counter share karein
builder.Services.AddSingleton<RateLimiterService>();

builder.Services.AddLogging();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();
app.Run();