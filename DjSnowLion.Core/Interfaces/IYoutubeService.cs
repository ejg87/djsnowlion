using DjSnowLion.Core.DTOs;

namespace DjSnowLion.Core.Interfaces;

public interface IYouTubeService
{
    Task<IReadOnlyList<VideoDto>> GetVideosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<VideoDto>> GetVideosByPlaylistAsync(string playlistId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetPlaylistsAsync(CancellationToken cancellationToken = default);
}