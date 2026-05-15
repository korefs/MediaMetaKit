using FluentAssertions;

namespace MediaMetaKit.Tests;

public sealed class M3UParserTests
{
    [Fact]
    public void Parse_ShouldReadLiveChannel()
    {
        var content = """
            #EXTM3U
            #EXTINF:-1 tvg-id="globo.br" tvg-name="Globo RJ" tvg-logo="https://example.com/globo.png" group-title="Canais Abertos",Globo RJ
            https://example.com/live/globo/index.m3u8
            """;

        var result = M3UParser.Parse(content);

        result.Warnings.Should().BeEmpty();
        result.Catalog.Items.Should().ContainSingle();
        var item = result.Catalog.Items[0];
        item.Kind.Should().Be(MediaKind.Live);
        item.Title.Should().Be("Globo RJ");
        item.StreamUrl.Should().Be("https://example.com/live/globo/index.m3u8");
        item.LogoUrl.Should().Be("https://example.com/globo.png");
        item.GroupTitle.Should().Be("Canais Abertos");
    }

    [Fact]
    public void Parse_ShouldReadMovie()
    {
        var content = """
            #EXTM3U
            #EXTINF:-1 tvg-id="" tvg-name="Mikaela (2025)" tvg-logo="https://example.com/poster.jpg" group-title="Filmes",Mikaela (2025)
            https://example.com/movie/user/pass/12345.mp4
            """;

        var item = M3UParser.Parse(content).Catalog.Items.Single();

        item.Kind.Should().Be(MediaKind.Movie);
        item.Title.Should().Be("Mikaela");
        item.Year.Should().Be(2025);
        item.PosterUrl.Should().Be("https://example.com/poster.jpg");
        item.ContainerExtension.Should().Be("mp4");
    }

    [Fact]
    public void Parse_ShouldExtractExtInfAttributes()
    {
        var content = """
            #EXTINF:123 tvg-id="id-1" tvg-name="Channel" tvg-logo="logo.png" group-title="News" tvg-shift="-3",Display Name
            https://example.com/live/channel.m3u8
            """;

        var item = M3UParser.Parse(content).Catalog.Items.Single();

        item.Id.Should().Be("id-1");
        item.Title.Should().Be("Channel");
        item.Duration.Should().Be(TimeSpan.FromSeconds(123));
        item.GroupTitle.Should().Be("News");
    }

    [Fact]
    public void Parse_ShouldPreserveUnknownAttributes()
    {
        var content = """
            #EXTINF:-1 tvg-name="Channel" custom-tag="abc",Channel
            https://example.com/live/channel.m3u8
            """;

        var item = M3UParser.Parse(content).Catalog.Items.Single();

        item.Metadata.Should().ContainKey("custom-tag");
        item.Metadata["custom-tag"].Should().Be("abc");
    }

    [Fact]
    public void Parse_ShouldWarnWhenItemHasNoUrl()
    {
        var result = M3UParser.Parse("""#EXTINF:-1 tvg-name="Missing",Missing""");

        result.Warnings.Should().ContainSingle(warning => warning.Code == "M3U_ITEM_WITHOUT_URL");
    }

    [Fact]
    public void Parse_ShouldWarnWhenUrlHasNoExtInf()
    {
        var result = M3UParser.Parse("https://example.com/live/channel.m3u8");

        result.Warnings.Should().ContainSingle(warning => warning.Code == "M3U_URL_WITHOUT_EXTINF");
        result.Catalog.Items.Should().BeEmpty();
    }
}
