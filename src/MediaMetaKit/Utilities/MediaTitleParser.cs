using System.Text.RegularExpressions;

namespace MediaMetaKit;

public static partial class MediaTitleParser
{
    public static int? ExtractYear(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var match = YearRegex().Match(title);
        return match.Success && int.TryParse(match.Groups["year"].Value, out var year) ? year : null;
    }

    public static string CleanTitle(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var cleaned = YearRegex().Replace(title, string.Empty);
        cleaned = MultiSpaceRegex().Replace(cleaned, " ");
        return cleaned.Trim(' ', '-', '.', '_');
    }

    public static EpisodeInfo? ExtractEpisodeInfo(string title)
    {
        ArgumentNullException.ThrowIfNull(title);

        var sxe = SxeRegex().Match(title);
        if (sxe.Success)
        {
            return CreateEpisodeInfo(sxe);
        }

        var oneX = OneXRegex().Match(title);
        return oneX.Success ? CreateEpisodeInfo(oneX) : null;
    }

    private static EpisodeInfo CreateEpisodeInfo(Match match)
    {
        var seriesTitle = CleanPart(match.Groups["series"].Value);
        var episodeTitle = CleanPart(match.Groups["episode"].Value);

        return new EpisodeInfo
        {
            SeriesTitle = string.IsNullOrWhiteSpace(seriesTitle) ? null : seriesTitle,
            SeasonNumber = int.Parse(match.Groups["season"].Value),
            EpisodeNumber = int.Parse(match.Groups["episodeNumber"].Value),
            EpisodeTitle = string.IsNullOrWhiteSpace(episodeTitle) ? null : episodeTitle
        };
    }

    private static string CleanPart(string value) =>
        value.Trim(' ', '-', '.', '_');

    [GeneratedRegex(@"\((?<year>(?:19|20)\d{2})\)", RegexOptions.Compiled)]
    private static partial Regex YearRegex();

    [GeneratedRegex(@"\s+", RegexOptions.Compiled)]
    private static partial Regex MultiSpaceRegex();

    [GeneratedRegex(@"^(?:(?<series>.*?)\s*-\s*)?S(?<season>\d{1,2})E(?<episodeNumber>\d{1,3})(?:\s*-\s*(?<episode>.*))?$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex SxeRegex();

    [GeneratedRegex(@"^(?<series>.*?)(?:\s*-\s*|\s+)(?<season>\d{1,2})x(?<episodeNumber>\d{1,3})(?:\s*-\s*|\s+)?(?<episode>.*)?$", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex OneXRegex();
}
