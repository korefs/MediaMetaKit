using System.Text.Json;
using FluentAssertions;

namespace MediaMetaKit.Tests;

public sealed class XtreamNormalizerTests
{
    [Fact]
    public void NormalizeMovie_ShouldMapXtreamMovie()
    {
        using var document = JsonDocument.Parse("""
            {
              "num": 1,
              "name": "Mikaela (2025)",
              "title": "Mikaela",
              "year": "2025",
              "stream_type": "movie",
              "stream_id": 273674,
              "stream_icon": "https://example.com/poster.jpg",
              "rating": 6.1,
              "added": "1778249551",
              "category_id": "1",
              "container_extension": "mp4"
            }
            """);

        var item = XtreamNormalizer.NormalizeMovie(document.RootElement);

        item.Kind.Should().Be(MediaKind.Movie);
        item.Id.Should().Be("273674");
        item.Title.Should().Be("Mikaela");
        item.Year.Should().Be(2025);
        item.PosterUrl.Should().Be("https://example.com/poster.jpg");
        item.Rating.Should().Be(6.1);
        item.Source.Raw.Should().BeOfType<JsonElement>();
    }

    [Fact]
    public void NormalizeLive_ShouldMapXtreamLive()
    {
        using var document = JsonDocument.Parse("""
            {
              "num": 1,
              "name": "24Hs: 3 Palavrinhas",
              "stream_type": "live",
              "stream_id": 143936,
              "stream_icon": "https://example.com/logo.png",
              "epg_channel_id": null,
              "added": "1715749458",
              "category_id": "71"
            }
            """);

        var item = XtreamNormalizer.NormalizeLive(document.RootElement);

        item.Kind.Should().Be(MediaKind.Live);
        item.Id.Should().Be("143936");
        item.Title.Should().Be("24Hs: 3 Palavrinhas");
        item.LogoUrl.Should().Be("https://example.com/logo.png");
        item.CategoryId.Should().Be("71");
    }

    [Fact]
    public void NormalizeSeries_ShouldMapXtreamSeries()
    {
        using var document = JsonDocument.Parse("""
            {
              "num": 1,
              "name": "The Boys",
              "series_id": 999,
              "cover": "https://example.com/cover.jpg",
              "plot": "Descrição da série",
              "cast": "Actor A, Actor B",
              "director": "Director",
              "genre": "Action",
              "releaseDate": "2019-07-26",
              "rating": "8.7",
              "category_id": "10"
            }
            """);

        var item = XtreamNormalizer.NormalizeSeries(document.RootElement);

        item.Kind.Should().Be(MediaKind.Series);
        item.Id.Should().Be("999");
        item.Title.Should().Be("The Boys");
        item.Year.Should().Be(2019);
        item.Description.Should().Be("Descrição da série");
        item.Rating.Should().Be(8.7);
        item.Metadata.Should().ContainKey("genre");
    }
}
