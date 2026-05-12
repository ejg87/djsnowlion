using DjSnowLion.API.Configuration;
using DjSnowLion.API.Middleware;
using DjSnowLion.Core.Interfaces;
using DjSnowLion.Infrastructure.Services;
using Microsoft.Extensions.Caching.Memory;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────
// Serilog — structured logging
// ─────────────────────────────────────────
builder.Host.UseSerilog((context, config) =>
{
    config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console();
});

// ─────────────────────────────────────────
// Configuration — strongly typed & validated
// ─────────────────────────────────────────
builder.Services
    .AddOptions<YouTubeSettings>()
    .BindConfiguration(YouTubeSettings.SectionName)
    .ValidateDataAnnotations()
    .ValidateOnStart();

var youTubeSettings = builder.Configuration
    .GetSection(YouTubeSettings.SectionName)
    .Get<YouTubeSettings>() ?? throw new InvalidOperationException(
        "YouTube configuration section is missing from appsettings.json");

// ─────────────────────────────────────────
// Core services
// ─────────────────────────────────────────
builder.Services.AddMemoryCache();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ─────────────────────────────────────────
// Application services
// ─────────────────────────────────────────
builder.Services.AddSingleton<IYouTubeService>(sp => new YouTubeService(
    apiKey: youTubeSettings.ApiKey,
    channelId: youTubeSettings.ChannelId,
    maxResults: youTubeSettings.MaxResults,
    cacheExpirationMinutes: youTubeSettings.CacheExpirationMinutes,
    cache: sp.GetRequiredService<IMemoryCache>(),
    logger: sp.GetRequiredService<ILogger<YouTubeService>>()
));

// ─────────────────────────────────────────
// CORS — allow Angular dev server
// ─────────────────────────────────────────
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

var app = builder.Build();

// ─────────────────────────────────────────
// Middleware pipeline — order matters
// ─────────────────────────────────────────
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("DjSnowLionPolicy");
app.UseAuthorization();
app.MapControllers();

app.Run();