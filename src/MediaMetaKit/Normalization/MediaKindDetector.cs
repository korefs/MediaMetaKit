namespace MediaMetaKit;

public static class MediaKindDetector
{
    private static readonly string[] LiveGroupTerms = ["canais", "live", "tv", "abertos", "esportes", "noticias", "notícias", "news"];
    private static readonly string[] MovieGroupTerms = ["filmes", "movies", "vod"];

    public static MediaKind Detect(MediaKindDetectionInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        if (EqualsAny(input.SourceHint, "get_series", "series") ||
            EqualsAny(input.StreamType, "series"))
        {
            return MediaKind.Series;
        }

        if (MediaTitleParser.ExtractEpisodeInfo(input.Title ?? string.Empty) is not null ||
            Contains(input.Url, "/series/"))
        {
            return MediaKind.Episode;
        }

        if (EqualsAny(input.StreamType, "movie") ||
            Contains(input.Url, "/movie/") ||
            MediaTitleParser.ExtractYear(input.Title ?? string.Empty) is not null ||
            HasExtension(input.ContainerExtension, "mp4", "mkv", "avi", "mov") ||
            ContainsAny(input.GroupTitle, MovieGroupTerms))
        {
            return MediaKind.Movie;
        }

        if (EqualsAny(input.StreamType, "live") ||
            Contains(input.Url, "/live/") ||
            ContainsAny(input.GroupTitle, LiveGroupTerms) ||
            HasExtension(input.ContainerExtension, "m3u8"))
        {
            return MediaKind.Live;
        }

        return MediaKind.Unknown;
    }

    private static bool EqualsAny(string? value, params string[] candidates) =>
        value is not null && candidates.Any(candidate => value.Equals(candidate, StringComparison.OrdinalIgnoreCase));

    private static bool Contains(string? value, string text) =>
        value?.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;

    private static bool ContainsAny(string? value, string[] terms) =>
        value is not null && terms.Any(term => value.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);

    private static bool HasExtension(string? extension, params string[] candidates)
    {
        if (string.IsNullOrWhiteSpace(extension))
        {
            return false;
        }

        var normalized = extension.Trim().TrimStart('.');
        return candidates.Any(candidate => normalized.Equals(candidate, StringComparison.OrdinalIgnoreCase));
    }
}
