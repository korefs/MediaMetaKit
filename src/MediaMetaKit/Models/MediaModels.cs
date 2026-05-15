namespace MediaMetaKit;

public enum MediaKind
{
    Unknown = 0,
    Live = 1,
    Movie = 2,
    Series = 3,
    Episode = 4
}

public sealed record NormalizedMediaItem
{
    public required string Id { get; init; }

    public MediaKind Kind { get; init; } = MediaKind.Unknown;

    public required string Title { get; init; }

    public string? OriginalTitle { get; init; }

    public int? Year { get; init; }

    public string? Description { get; init; }

    public string? LogoUrl { get; init; }

    public string? PosterUrl { get; init; }

    public string? BackdropUrl { get; init; }

    public string? CategoryId { get; init; }

    public string? CategoryName { get; init; }

    public string? GroupTitle { get; init; }

    public string? StreamUrl { get; init; }

    public string? StreamId { get; init; }

    public string? ContainerExtension { get; init; }

    public int? SeasonNumber { get; init; }

    public int? EpisodeNumber { get; init; }

    public string? EpisodeTitle { get; init; }

    public string? SeriesId { get; init; }

    public TimeSpan? Duration { get; init; }

    public double? Rating { get; init; }

    public DateTimeOffset? AddedAt { get; init; }

    public MediaSource Source { get; init; } = MediaSource.Unknown;

    public IReadOnlyDictionary<string, object?> Metadata { get; init; } =
        new Dictionary<string, object?>();
}

public enum MediaSourceType
{
    Unknown = 0,
    M3U = 1,
    Xtream = 2,
    Json = 3
}

public sealed record MediaSource
{
    public static readonly MediaSource Unknown = new()
    {
        Type = MediaSourceType.Unknown
    };

    public MediaSourceType Type { get; init; }

    public object? Raw { get; init; }
}

public sealed record NormalizedCatalog
{
    public IReadOnlyList<NormalizedMediaItem> Items { get; init; } =
        Array.Empty<NormalizedMediaItem>();

    public IReadOnlyList<MediaCategory> Categories { get; init; } =
        Array.Empty<MediaCategory>();

    public CatalogStats Stats { get; init; } = CatalogStats.Empty;
}

public sealed record MediaCategory
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public MediaKind? Kind { get; init; }
}

public sealed record CatalogStats
{
    public static readonly CatalogStats Empty = new();

    public int Total { get; init; }

    public int Live { get; init; }

    public int Movies { get; init; }

    public int Series { get; init; }

    public int Episodes { get; init; }

    public int Unknown { get; init; }
}

public sealed record MediaParseResult
{
    public required NormalizedCatalog Catalog { get; init; }

    public IReadOnlyList<MediaParseWarning> Warnings { get; init; } =
        Array.Empty<MediaParseWarning>();
}

public sealed record MediaParseWarning
{
    public required string Code { get; init; }

    public required string Message { get; init; }

    public int? Line { get; init; }

    public string? Context { get; init; }
}

public sealed record EpisodeInfo
{
    public string? SeriesTitle { get; init; }

    public int SeasonNumber { get; init; }

    public int EpisodeNumber { get; init; }

    public string? EpisodeTitle { get; init; }
}

public sealed record MediaKindDetectionInput
{
    public string? Title { get; init; }

    public string? Url { get; init; }

    public string? GroupTitle { get; init; }

    public string? StreamType { get; init; }

    public string? ContainerExtension { get; init; }

    public string? SourceHint { get; init; }
}
