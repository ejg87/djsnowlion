using System.ComponentModel.DataAnnotations;

namespace DjSnowLion.API.Configuration;

public class YouTubeSettings
{
    public const string SectionName = "YouTube";

    [Required]
    public string ApiKey { get; init; } = string.Empty;

    [Required]
    public string ChannelId { get; init; } = string.Empty;

    [Range(1, 50)]
    public int MaxResults { get; init; } = 12;

    public int CacheExpirationMinutes { get; init; } = 60;
}