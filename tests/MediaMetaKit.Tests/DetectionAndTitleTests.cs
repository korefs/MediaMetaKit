using FluentAssertions;

namespace MediaMetaKit.Tests;

public sealed class DetectionAndTitleTests
{
    [Fact]
    public void Detect_ShouldDetectMovie()
    {
        var kind = MediaKindDetector.Detect(new MediaKindDetectionInput
        {
            Title = "Mikaela (2025)",
            Url = "https://example.com/movie/user/pass/12345.mp4",
            GroupTitle = "Filmes"
        });

        kind.Should().Be(MediaKind.Movie);
    }

    [Fact]
    public void Detect_ShouldDetectLive()
    {
        var kind = MediaKindDetector.Detect(new MediaKindDetectionInput
        {
            Url = "https://example.com/live/globo/index.m3u8",
            GroupTitle = "Canais Abertos"
        });

        kind.Should().Be(MediaKind.Live);
    }

    [Fact]
    public void Detect_ShouldDetectEpisode()
    {
        var kind = MediaKindDetector.Detect(new MediaKindDetectionInput
        {
            Title = "The Boys - S01E04 - A Fêmea da Espécie",
            Url = "https://example.com/series/user/pass/1.mp4"
        });

        kind.Should().Be(MediaKind.Episode);
    }

    [Fact]
    public void ExtractYear_ShouldReturnYear()
    {
        MediaTitleParser.ExtractYear("Mikaela (2025)").Should().Be(2025);
    }

    [Fact]
    public void CleanTitle_ShouldRemoveYear()
    {
        MediaTitleParser.CleanTitle("Mikaela (2025)").Should().Be("Mikaela");
    }

    [Fact]
    public void ExtractEpisodeInfo_ShouldParseSxe()
    {
        var info = MediaTitleParser.ExtractEpisodeInfo("The Boys - S01E04 - A Fêmea da Espécie");

        info.Should().BeEquivalentTo(new EpisodeInfo
        {
            SeriesTitle = "The Boys",
            SeasonNumber = 1,
            EpisodeNumber = 4,
            EpisodeTitle = "A Fêmea da Espécie"
        });
    }

    [Fact]
    public void ExtractEpisodeInfo_ShouldParseOneX()
    {
        var info = MediaTitleParser.ExtractEpisodeInfo("The Boys - 1x04 - A Fêmea da Espécie");

        info.Should().BeEquivalentTo(new EpisodeInfo
        {
            SeriesTitle = "The Boys",
            SeasonNumber = 1,
            EpisodeNumber = 4,
            EpisodeTitle = "A Fêmea da Espécie"
        });
    }
}
