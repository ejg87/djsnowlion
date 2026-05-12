namespace DjSnowLion.Infrastructure.YouTube;

public class PlaylistItemResponse
{
    public string Kind { get; set; } = string.Empty;
    public string NextPageToken { get; set; } = string.Empty;
    public List<PlaylistItem> Items { get; set; } = new();
}

public class PlaylistItem
{
    public string Kind { get; set; } = string.Empty;
    public string Id { get; set; } = string.Empty;
    public PlaylistItemSnippet Snippet { get; set; } = new();
    public PlaylistItemContentDetails ContentDetails { get; set; } = new();
}

public class PlaylistItemSnippet
{
    public DateTime PublishedAt { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public PlaylistItemThumbnails Thumbnails { get; set; } = new();
    public string PlaylistId { get; set; } = string.Empty;
    public string VideoOwnerChannelTitle { get; set; } = string.Empty;
}

public class PlaylistItemThumbnails
{
    public Thumbnail? Medium { get; set; }
    public Thumbnail? High { get; set; }
    public Thumbnail? MaxRes { get; set; }
}

public class Thumbnail
{
    public string Url { get; set; } = string.Empty;
    public int Width { get; set; }
    public int Height { get; set; }
}

public class PlaylistItemContentDetails
{
    public string VideoId { get; set; } = string.Empty;
}

public class PlaylistListResponse
{
    public string Kind { get; set; } = string.Empty;
    public string NextPageToken { get; set; } = string.Empty;
    public List<PlaylistResource> Items { get; set; } = new();
}

public class PlaylistResource
{
    public string Id { get; set; } = string.Empty;
    public PlaylistSnippet Snippet { get; set; } = new();
}

public class PlaylistSnippet
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}