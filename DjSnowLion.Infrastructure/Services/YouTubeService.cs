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
        if (_cache.TryGetValue(PlaylistsCacheKey, out IReadOnlyList<string>? cached) && cached is not null)
            return cached;

        var youtubeService = BuildGoogleYouTubeService();

        var request = youtubeService.Playlists.List("snippet");
        request.ChannelId = _channelId;
        request.MaxResults = 50;

        var response = await _retryPolicy.ExecuteAsync(async () =>
            await request.ExecuteAsync(cancellationToken));

        var playlists = response.Items
            .Select(p => p.Snippet.Title)
            .ToList()
            .AsReadOnly();

        _cache.Set(PlaylistsCacheKey, playlists, TimeSpan.FromMinutes(_cacheExpirationMinutes));

        return playlists;
    }

    private async Task<IReadOnlyList<Video>> FetchAllVideosFromYouTubeAsync(
        CancellationToken cancellationToken)
    {
        var youtubeService = BuildGoogleYouTubeService();
        var allVideos = new List<Video>();

        var playlistsRequest = youtubeService.Playlists.List("snippet");
        playlistsRequest.ChannelId = _channelId;
        playlistsRequest.MaxResults = 50;

        var playlistsResponse = await playlistsRequest.ExecuteAsync(cancellationToken);

        foreach (var playlist in playlistsResponse.Items)
        {
            var pageToken = string.Empty;

            do
            {
                var itemsRequest = youtubeService.PlaylistItems.List("snippet,contentDetails");
                itemsRequest.PlaylistId = playlist.Id;
                itemsRequest.MaxResults = _maxResults;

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
                        PlaylistId = playlist.Id,
                        PlaylistTitle = playlist.Snippet.Title
                    });

                allVideos.AddRange(videos);
                pageToken = itemsResponse.NextPageToken ?? string.Empty;

            } while (!string.IsNullOrEmpty(pageToken));
        }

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