using System.Globalization;

namespace MediaMetaKit;

public static class M3UParser
{
    public static MediaParseResult Parse(string content, M3UParserOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(content);

        options ??= new M3UParserOptions();
        var items = new List<NormalizedMediaItem>();
        var warnings = new List<MediaParseWarning>();
        PendingM3UItem? pending = null;
        var lineNumber = 0;

        using var reader = new StringReader(content);
        string? line;
        while ((line = reader.ReadLine()) is not null)
        {
            lineNumber++;
            var trimmed = line.Trim();
            if (trimmed.Length == 0)
            {
                continue;
            }

            if (trimmed.StartsWith("#EXTM3U", StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            if (trimmed.StartsWith("#EXTINF:", StringComparison.OrdinalIgnoreCase))
            {
                if (pending is not null)
                {
                    warnings.Add(Warning("M3U_ITEM_WITHOUT_URL", "An EXTINF item was not followed by a stream URL.", pending.Line, pending.Title));
                }

                pending = ParseExtInf(trimmed, lineNumber, warnings);
                continue;
            }

            if (pending is not null)
            {
                items.Add(CreateItem(pending, trimmed, items.Count, options));
                pending = null;
                continue;
            }

            warnings.Add(LooksLikeUrl(trimmed)
                ? Warning("M3U_URL_WITHOUT_EXTINF", "A stream URL was found without a preceding EXTINF item.", lineNumber, trimmed)
                : Warning("M3U_INVALID_LINE", "A non-empty line could not be parsed.", lineNumber, trimmed));
        }

        if (pending is not null)
        {
            warnings.Add(Warning("M3U_ITEM_WITHOUT_URL", "An EXTINF item was not followed by a stream URL.", pending.Line, pending.Title));
        }

        return new MediaParseResult
        {
            Catalog = CatalogBuilder.FromItems(items),
            Warnings = warnings
        };
    }

    private static PendingM3UItem ParseExtInf(string line, int lineNumber, List<MediaParseWarning> warnings)
    {
        var payload = line["#EXTINF:".Length..];
        var commaIndex = FindUnquotedComma(payload);
        var header = commaIndex >= 0 ? payload[..commaIndex].Trim() : payload.Trim();
        var title = commaIndex >= 0 ? payload[(commaIndex + 1)..].Trim() : string.Empty;

        if (commaIndex < 0)
        {
            warnings.Add(Warning("M3U_INVALID_EXTINF", "An EXTINF line did not contain a title separator comma.", lineNumber, line));
        }

        var firstSpace = FindFirstWhitespace(header);
        var durationText = firstSpace >= 0 ? header[..firstSpace] : header;
        var attributesText = firstSpace >= 0 ? header[(firstSpace + 1)..] : string.Empty;

        return new PendingM3UItem(
            lineNumber,
            title,
            ParseDuration(durationText),
            ParseAttributes(attributesText),
            line);
    }

    private static NormalizedMediaItem CreateItem(PendingM3UItem pending, string url, int index, M3UParserOptions options)
    {
        var attributes = pending.Attributes;
        var tvgId = GetAttribute(attributes, "tvg-id");
        var tvgName = GetAttribute(attributes, "tvg-name");
        var logo = GetAttribute(attributes, "tvg-logo");
        var groupTitle = GetAttribute(attributes, "group-title");
        var rawTitle = FirstNonWhiteSpace(tvgName, pending.Title, url) ?? url;
        var extension = TryGetExtension(url);
        var episode = MediaTitleParser.ExtractEpisodeInfo(rawTitle);
        var kind = options.DetectMediaKind
            ? MediaKindDetector.Detect(new MediaKindDetectionInput
            {
                Title = rawTitle,
                Url = url,
                GroupTitle = groupTitle,
                ContainerExtension = extension,
                SourceHint = "m3u"
            })
            : MediaKind.Unknown;

        var metadata = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        if (options.PreserveRawAttributes)
        {
            foreach (var attribute in attributes)
            {
                if (!IsKnownM3UAttribute(attribute.Key))
                {
                    metadata[attribute.Key] = attribute.Value;
                }
            }

            metadata["m3u.attributes"] = new Dictionary<string, string>(attributes, StringComparer.OrdinalIgnoreCase);
        }

        var title = options.NormalizeTitles ? MediaTitleParser.CleanTitle(rawTitle) : rawTitle.Trim();

        return new NormalizedMediaItem
        {
            Id = FirstNonWhiteSpace(tvgId, url, $"m3u:{pending.Line}:{index}")!,
            Kind = kind,
            Title = string.IsNullOrWhiteSpace(title) ? rawTitle : title,
            OriginalTitle = rawTitle,
            Year = MediaTitleParser.ExtractYear(rawTitle),
            LogoUrl = logo,
            PosterUrl = kind is MediaKind.Movie or MediaKind.Series or MediaKind.Episode ? logo : null,
            CategoryName = groupTitle,
            GroupTitle = groupTitle,
            StreamUrl = url,
            StreamId = string.IsNullOrWhiteSpace(tvgId) ? null : tvgId,
            ContainerExtension = extension,
            SeasonNumber = episode?.SeasonNumber,
            EpisodeNumber = episode?.EpisodeNumber,
            EpisodeTitle = episode?.EpisodeTitle,
            Duration = pending.Duration,
            Source = new MediaSource
            {
                Type = MediaSourceType.M3U,
                Raw = pending.RawLine
            },
            Metadata = metadata
        };
    }

    private static Dictionary<string, string> ParseAttributes(string text)
    {
        var attributes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var index = 0;

        while (index < text.Length)
        {
            while (index < text.Length && char.IsWhiteSpace(text[index]))
            {
                index++;
            }

            var keyStart = index;
            while (index < text.Length && !char.IsWhiteSpace(text[index]) && text[index] != '=')
            {
                index++;
            }

            if (keyStart == index)
            {
                index++;
                continue;
            }

            var key = text[keyStart..index];
            while (index < text.Length && char.IsWhiteSpace(text[index]))
            {
                index++;
            }

            if (index >= text.Length || text[index] != '=')
            {
                continue;
            }

            index++;
            while (index < text.Length && char.IsWhiteSpace(text[index]))
            {
                index++;
            }

            attributes[key] = ReadAttributeValue(text, ref index);
        }

        return attributes;
    }

    private static string ReadAttributeValue(string text, ref int index)
    {
        if (index < text.Length && text[index] == '"')
        {
            index++;
            var valueStart = index;
            while (index < text.Length && text[index] != '"')
            {
                index++;
            }

            var value = text[valueStart..index];
            if (index < text.Length && text[index] == '"')
            {
                index++;
            }

            return value;
        }

        var start = index;
        while (index < text.Length && !char.IsWhiteSpace(text[index]))
        {
            index++;
        }

        return text[start..index];
    }

    private static TimeSpan? ParseDuration(string text)
    {
        if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds) || seconds < 0)
        {
            return null;
        }

        return TimeSpan.FromSeconds(seconds);
    }

    private static int FindUnquotedComma(string text)
    {
        var quoted = false;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '"')
            {
                quoted = !quoted;
            }
            else if (text[i] == ',' && !quoted)
            {
                return i;
            }
        }

        return -1;
    }

    private static int FindFirstWhitespace(string text)
    {
        for (var i = 0; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                return i;
            }
        }

        return -1;
    }

    private static string? GetAttribute(Dictionary<string, string> attributes, string key) =>
        attributes.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : null;

    private static string? FirstNonWhiteSpace(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));

    private static bool IsKnownM3UAttribute(string key) =>
        key.Equals("tvg-id", StringComparison.OrdinalIgnoreCase) ||
        key.Equals("tvg-name", StringComparison.OrdinalIgnoreCase) ||
        key.Equals("tvg-logo", StringComparison.OrdinalIgnoreCase) ||
        key.Equals("group-title", StringComparison.OrdinalIgnoreCase) ||
        key.Equals("tvg-shift", StringComparison.OrdinalIgnoreCase);

    private static bool LooksLikeUrl(string line) =>
        Uri.TryCreate(line, UriKind.Absolute, out _) ||
        line.StartsWith("/", StringComparison.Ordinal) ||
        line.StartsWith("\\", StringComparison.Ordinal);

    private static string? TryGetExtension(string url)
    {
        var span = url.AsSpan();
        var query = span.IndexOfAny('?', '#');
        if (query >= 0)
        {
            span = span[..query];
        }

        var slash = span.LastIndexOfAny('/', '\\');
        var file = slash >= 0 ? span[(slash + 1)..] : span;
        var dot = file.LastIndexOf('.');
        return dot >= 0 && dot < file.Length - 1 ? file[(dot + 1)..].ToString().ToLowerInvariant() : null;
    }

    private static MediaParseWarning Warning(string code, string message, int? line, string? context) =>
        new()
        {
            Code = code,
            Message = message,
            Line = line,
            Context = context
        };

    private sealed record PendingM3UItem(
        int Line,
        string Title,
        TimeSpan? Duration,
        Dictionary<string, string> Attributes,
        string RawLine);
}

public sealed record M3UParserOptions
{
    public bool PreserveRawAttributes { get; init; } = true;

    public bool DetectMediaKind { get; init; } = true;

    public bool NormalizeTitles { get; init; } = true;
}
