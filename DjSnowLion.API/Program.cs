using DjSnowLion.API.Configuration;
using DjSnowLion.API.Middleware;
using DjSnowLion.Core.Interfaces;
using DjSnowLion.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

Console.WriteLine("Step 1: Starting...");
var builder = WebApplication.CreateBuilder(args);
Console.WriteLine("Step 2: Builder created...");

builder.Host.UseSerilog((context, config) =>
{
    config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console();
});

Console.WriteLine("Step 3: Serilog configured...");

builder.Services
    .AddOptions<YouTubeSettings>()
    .BindConfiguration(YouTubeSettings.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

Console.WriteLine("Step 4: Options configured...");

var youTubeSettings = builder.Configuration
    .GetSection(YouTubeSettings.SectionName)
    .Get<YouTubeSettings>() ?? throw new InvalidOperationException(
        "YouTube configuration section is missing from appsettings.json");

Console.WriteLine($"Step 5: YouTube settings loaded. ApiKey length: {youTubeSettings.ApiKey.Length}");

builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

Console.WriteLine("Step 6: Core services added...");

builder.Services.AddSingleton<IYouTubeService>(sp => new YouTubeService(
    apiKey: youTubeSettings.ApiKey,
    channelId: youTubeSettings.ChannelId,
    maxResults: youTubeSettings.MaxResults,
    cacheExpirationMinutes: youTubeSettings.CacheExpirationMinutes,
    cache: sp.GetRequiredService<IMemoryCache>(),
    logger: sp.GetRequiredService<ILogger<YouTubeService>>()
));

Console.WriteLine("Step 7: YouTube service registered...");

builder.Services.AddCors(options =>
{
    options.AddPolicy("DjSnowLionPolicy", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://djsnowlion.com",
                "https://www.djsnowlion.com")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

Console.WriteLine("Step 8: CORS configured...");

var app = builder.Build();

Console.WriteLine("Step 9: App built...");

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("DjSnowLionPolicy");
app.UseAuthorization();
app.MapControllers();

Console.WriteLine("Step 10: Middleware pipeline configured. Starting app...");

app.Run();