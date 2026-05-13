using DjSnowLion.Core.DTOs;
using DjSnowLion.Core.Interfaces;
using DjSnowLion.Core.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Polly;
using Polly.Retry;
using GoogleYouTubeService = Google.Apis.YouTube.v3.YouTubeService;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;

namespace DjSnowLion.Infrastructure.Services;

public class YouTubeService : IYouTubeService
{
    private readonly string _apiKey;
    private readonly string _channelId;
    private readonly int _maxResults;
    private readonly int _cacheExpirationMinutes;
    private readonly IMemoryCache _cache;
    private readonly ILogger<YouTubeService> _logger;
    private readonly AsyncRetryPolicy _retryPolicy;

    private const string VideosCacheKey = "youtube_videos";
    private const string PlaylistsCacheKey = "youtube_playlists";

    public YouTubeService(
        string apiKey,
        string channelId,
        int maxResults,
        int cacheExpirationMinutes,
        IMemoryCache cache,
        ILogger<YouTubeService> logger)
    {
        _apiKey = apiKey;
        _channelId = channelId;
        _maxResults = maxResults;
        _cacheExpirationMinutes = cacheExpirationMinutes;
        _cache = cache;
        _logger = logger;
        _retryPolicy = BuildRetryPolicy();
    }

    public async Task<IReadOnlyList<VideoDto>> GetVideosAsync(
        CancellationToken cancellationToken = default)
    {
        if (_cache.TryGetValue(VideosCacheKey, out IReadOnlyList<VideoDto>? cached) && cached is not null)
        {
            _logger.LogInformation("Returning {Count} videos from cache", cached.Count);
            return cached;
        }

        _logger.LogInformation("Cache miss — fetching videos from YouTube API");

        var videos = await _retryPolicy.ExecuteAsync(async () =>
            await FetchAllVideosFromYouTubeAsync(cancellationToken));

        var dtos = videos.Select(MapToDto).ToList().AsReadOnly();

        _cache.Set(VideosCacheKey, dtos, TimeSpan.FromMinutes(_cacheExpirationMinutes));

        _logger.LogInformation("Cached {Count} videos for {Minutes} minutes",
            dtos.Count, _cacheExpirationMinutes);

        return dtos;
    }

    public async Task<IReadOnlyList<VideoDto>> GetVideosByPlaylistAsync(
        string playlistId,
        CancellationToken cancellationToken = default)
    {
        var allVideos = await GetVideosAsync(cancellationToken);
        return allVideos.Where(v => v.PlaylistId == playlistId).ToList().AsReadOnly();
    }

    public async Task<IReadOnlyList<string>> GetPlaylistsAsync(
    CancellationToken cancellationToken = default)
    {
        var videos = await GetVideosAsync(cancellationToken);
        var titles = videos.Select(v => v.PlaylistTitle).Distinct().ToList().AsReadOnly();
        return titles;
    }

    private async Task<IReadOnlyList<Video>> FetchAllVideosFromYouTubeAsync(
    CancellationToken cancellationToken)
    {
        var youtubeService = BuildGoogleYouTubeService();
        var allVideos = new List<Video>();

        // Step 1 — Get the channel's uploads playlist ID
        var channelRequest = youtubeService.Channels.List("contentDetails");
        channelRequest.Id = _channelId;

        var channelResponse = await channelRequest.ExecuteAsync(cancellationToken);
        var uploadsPlaylistId = channelResponse.Items
            .FirstOrDefault()
            ?.ContentDetails
            ?.RelatedPlaylists
            ?.Uploads;

        if (string.IsNullOrEmpty(uploadsPlaylistId))
        {
            _logger.LogWarning("No uploads playlist found for channel {ChannelId}", _channelId);
            return allVideos.AsReadOnly();
        }

        _logger.LogInformation("Found uploads playlist: {PlaylistId}", uploadsPlaylistId);

        // Step 2 — Fetch ALL videos paginating through all results
        var pageToken = string.Empty;

        do
        {
            var itemsRequest = youtubeService.PlaylistItems.List("snippet,contentDetails");
            itemsRequest.PlaylistId = uploadsPlaylistId;
            itemsRequest.MaxResults = 50;

            if (!string.IsNullOrEmpty(pageToken))
                itemsRequest.PageToken = pageToken;

            var itemsResponse = await itemsRequest.ExecuteAsync(cancellationToken);

            var videos = itemsResponse.Items
                .Where(i => !string.IsNullOrEmpty(i.ContentDetails.VideoId))
                .Select(i => new Video
                {
                    Id = i.ContentDetails.VideoId,
                    Title = i.Snippet.Title,
                    Description = i.Snippet.Description,
                    ThumbnailUrl = i.Snippet.Thumbnails.Maxres?.Url
                        ?? i.Snippet.Thumbnails.High?.Url
                        ?? i.Snippet.Thumbnails.Medium?.Url
                        ?? string.Empty,
                    VideoUrl = $"https://www.youtube.com/watch?v={i.ContentDetails.VideoId}",
                    PublishedAt = i.Snippet.PublishedAtDateTimeOffset?.UtcDateTime ?? DateTime.UtcNow,
                    PlaylistId = uploadsPlaylistId,
                    PlaylistTitle = "All Videos"
                });

            allVideos.AddRange(videos);
            pageToken = itemsResponse.NextPageToken ?? string.Empty;

            _logger.LogInformation("Fetched {Count} videos so far...", allVideos.Count);

        } while (!string.IsNullOrEmpty(pageToken));

        _logger.LogInformation("Total videos fetched: {Count}", allVideos.Count);

        return allVideos.AsReadOnly();
    }

    private static VideoDto MapToDto(Video video) => new()
    {
        Id = video.Id,
        Title = video.Title,
        Description = video.Description,
        ThumbnailUrl = video.ThumbnailUrl,
        VideoUrl = video.VideoUrl,
        PublishedAt = video.PublishedAt.ToString("MMMM dd, yyyy"),
        ViewCount = video.ViewCount,
        PlaylistId = video.PlaylistId,
        PlaylistTitle = video.PlaylistTitle
    };

    private GoogleYouTubeService BuildGoogleYouTubeService() =>
        new(new BaseClientService.Initializer
        {
            ApiKey = _apiKey,
            ApplicationName = "DjSnowLion"
        });

    private AsyncRetryPolicy BuildRetryPolicy() =>
        Policy
            .Handle<Exception>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt)),
                onRetry: (exception, timeSpan, attempt, _) =>
                {
                    _logger.LogWarning(
                        "YouTube API call failed (attempt {Attempt}). Retrying in {Delay}s. Error: {Message}",
                        attempt, timeSpan.TotalSeconds, exception.Message);
                });
}