using DjSnowLion.Core.DTOs;
using DjSnowLion.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DjSnowLion.API.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class VideosController : ControllerBase
{
    private readonly IYouTubeService _youTubeService;
    private readonly ILogger<VideosController> _logger;

    public VideosController(
        IYouTubeService youTubeService,
        ILogger<VideosController> logger)
    {
        _youTubeService = youTubeService;
        _logger = logger;
    }

    /// <summary>
    /// Gets all videos from the DJ Snow Lion YouTube channel
    /// </summary>
    /// <returns>A list of all videos across all playlists</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VideoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetVideos(CancellationToken cancellationToken)
    {
        _logger.LogInformation("GET /api/v1/videos requested");
        var videos = await _youTubeService.GetVideosAsync(cancellationToken);
        return Ok(videos);
    }

    /// <summary>
    /// Gets videos filtered by playlist ID
    /// </summary>
    /// <param name="playlistId">The YouTube playlist ID to filter by</param>
    /// <returns>A list of videos in the specified playlist</returns>
    [HttpGet("playlist/{playlistId}")]
    [ProducesResponseType(typeof(IReadOnlyList<VideoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetVideosByPlaylist(
        string playlistId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("GET /api/v1/videos/playlist/{PlaylistId} requested", playlistId);

        if (string.IsNullOrWhiteSpace(playlistId))
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid playlist ID",
                Detail = "Playlist ID cannot be empty",
                Status = StatusCodes.Status400BadRequest
            });

        var videos = await _youTubeService.GetVideosByPlaylistAsync(playlistId, cancellationToken);

        if (!videos.Any())
            return NotFound(new ProblemDetails
            {
                Title = "Playlist not found",
                Detail = $"No videos found for playlist ID: {playlistId}",
                Status = StatusCodes.Status404NotFound
            });

        return Ok(videos);
    }

    /// <summary>
    /// Gets all playlist names for the DJ Snow Lion channel
    /// </summary>
    /// <returns>A list of playlist names</returns>
    [HttpGet("playlists")]
    [ProducesResponseType(typeof(IReadOnlyList<string>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetPlaylists(CancellationToken cancellationToken)
    {
        _logger.LogInformation("GET /api/v1/videos/playlists requested");
        var playlists = await _youTubeService.GetPlaylistsAsync(cancellationToken);
        return Ok(playlists);
    }
}