using System.Globalization;
using System.Text.Json;

namespace MediaMetaKit;

public static class XtreamNormalizer
{
    public static NormalizedMediaItem NormalizeMovie(JsonElement input)
    {
        var name = JsonValue.GetString(input, "name") ?? JsonValue.GetString(input, "title") ?? "Untitled";
        var title = JsonValue.GetString(input, "title") ?? MediaTitleParser.CleanTitle(name);
        var streamId = JsonValue.GetInt32(input, "stream_id");
        var icon = JsonValue.GetString(input, "stream_icon");

        return new NormalizedMediaItem
        {
            Id = streamId?.ToString(CultureInfo.InvariantCulture) ?? name,
            Kind = MediaKind.Movie,
            Title = title,
            OriginalTitle = name,
            Year = ParseYear(JsonValue.GetString(input, "year")) ?? MediaTitleParser.ExtractYear(name),
            LogoUrl = icon,
            PosterUrl = icon,
            StreamId = streamId?.ToString(CultureInfo.InvariantCulture),
            CategoryId = JsonValue.GetString(input, "category_id"),
            ContainerExtension = JsonValue.GetString(input, "container_extension"),
            Rating = JsonValue.GetDouble(input, "rating"),
            AddedAt = ParseUnixTimestamp(JsonValue.GetString(input, "added")),
            Source = CreateXtreamSource(input)
        };
    }

    public static NormalizedMediaItem NormalizeLive(JsonElement input)
    {
        var name = JsonValue.GetString(input, "name") ?? JsonValue.GetString(input, "title") ?? "Untitled";
        var streamId = JsonValue.GetInt32(input, "stream_id");
        var icon = JsonValue.GetString(input, "stream_icon");

        return new NormalizedMediaItem
        {
            Id = streamId?.ToString(CultureInfo.InvariantCulture) ?? name,
            Kind = MediaKind.Live,
            Title = name,
            OriginalTitle = name,
            LogoUrl = icon,
            StreamId = streamId?.ToString(CultureInfo.InvariantCulture),
            CategoryId = JsonValue.GetString(input, "category_id"),
            Rating = JsonValue.GetDouble(input, "rating"),
            AddedAt = ParseUnixTimestamp(JsonValue.GetString(input, "added")),
            Source = CreateXtreamSource(input)
        };
    }

    public static NormalizedMediaItem NormalizeSeries(JsonElement input)
    {
        var name = JsonValue.GetString(input, "name") ?? JsonValue.GetString(input, "title") ?? "Untitled";
        var seriesId = JsonValue.GetInt32(input, "series_id");
        var cover = JsonValue.GetString(input, "cover") ?? JsonValue.GetString(input, "stream_icon");
        var releaseDate = JsonValue.GetString(input, "releaseDate");

        return new NormalizedMediaItem
        {
            Id = seriesId?.ToString(CultureInfo.InvariantCulture) ?? name,
            Kind = MediaKind.Series,
            Title = name,
            OriginalTitle = name,
            Year = ParseReleaseYear(releaseDate) ?? MediaTitleParser.ExtractYear(name),
            Description = JsonValue.GetString(input, "plot"),
            LogoUrl = cover,
            PosterUrl = cover,
            SeriesId = seriesId?.ToString(CultureInfo.InvariantCulture),
            CategoryId = JsonValue.GetString(input, "category_id"),
            Rating = JsonValue.GetDouble(input, "rating"),
            Source = CreateXtreamSource(input),
            Metadata = CreateSeriesMetadata(input)
        };
    }

    public static IReadOnlyList<NormalizedMediaItem> NormalizeItems(JsonElement input)
    {
        if (input.ValueKind == JsonValueKind.Array)
        {
            var items = new List<NormalizedMediaItem>();
            foreach (var element in input.EnumerateArray())
            {
                if (element.ValueKind == JsonValueKind.Object)
                {
                    items.Add(NormalizeByShape(element));
                }
            }

            return items;
        }

        return input.ValueKind == JsonValueKind.Object
            ? [NormalizeByShape(input)]
            : Array.Empty<NormalizedMediaItem>();
    }

    public static IReadOnlyList<NormalizedMediaItem> NormalizeItems(string json)
    {
        ArgumentNullException.ThrowIfNull(json);

        using var document = JsonDocument.Parse(json);
        return NormalizeItems(document.RootElement);
    }

    private static NormalizedMediaItem NormalizeByShape(JsonElement input)
    {
        var streamType = JsonValue.GetString(input, "stream_type");
        if (streamType?.Equals("live", StringComparison.OrdinalIgnoreCase) == true)
        {
            return NormalizeLive(input);
        }

        if (streamType?.Equals("movie", StringComparison.OrdinalIgnoreCase) == true)
        {
            return NormalizeMovie(input);
        }

        if (input.TryGetProperty("series_id", out _) ||
            streamType?.Equals("series", StringComparison.OrdinalIgnoreCase) == true)
        {
            return NormalizeSeries(input);
        }

        var detected = MediaKindDetector.Detect(new MediaKindDetectionInput
        {
            Title = JsonValue.GetString(input, "name") ?? JsonValue.GetString(input, "title"),
            StreamType = streamType,
            ContainerExtension = JsonValue.GetString(input, "container_extension"),
            SourceHint = "xtream"
        });

        return detected switch
        {
            MediaKind.Live => NormalizeLive(input),
            MediaKind.Series => NormalizeSeries(input),
            _ => NormalizeMovie(input)
        };
    }

    private static Dictionary<string, object?> CreateSeriesMetadata(JsonElement input)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        AddIfPresent(metadata, "cast", JsonValue.GetString(input, "cast"));
        AddIfPresent(metadata, "director", JsonValue.GetString(input, "director"));
        AddIfPresent(metadata, "genre", JsonValue.GetString(input, "genre"));
        AddIfPresent(metadata, "releaseDate", JsonValue.GetString(input, "releaseDate"));
        return metadata;
    }

    private static void AddIfPresent(Dictionary<string, object?> metadata, string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            metadata[key] = value;
        }
    }

    private static int? ParseYear(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year) ? year : null;

    private static int? ParseReleaseYear(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var date)
            ? date.Year
            : ParseYear(value);

    private static DateTimeOffset? ParseUnixTimestamp(string? value)
    {
        if (!long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var seconds))
        {
            return null;
        }

        try
        {
            return DateTimeOffset.FromUnixTimeSeconds(seconds);
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

    private static MediaSource CreateXtreamSource(JsonElement input) =>
        new()
        {
            Type = MediaSourceType.Xtream,
            Raw = input.Clone()
        };
}
