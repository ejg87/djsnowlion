namespace DjSnowLion.Core.Models;

public class Video
{
    public string Id { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string ThumbnailUrl { get; init; } = string.Empty;
    public string VideoUrl { get; init; } = string.Empty;
    public DateTime PublishedAt { get; init; }
    public long ViewCount { get; init; }
    public string PlaylistId { get; init; } = string.Empty;
    public string PlaylistTitle { get; init; } = string.Empty;
}