using FluentAssertions;

namespace MediaMetaKit.Tests;

public sealed class CatalogSearchTests
{
    [Fact]
    public void Search_ShouldIgnoreCase()
    {
        var catalog = CatalogBuilder.FromItems(
        [
            Item("1", "Peaky Blinders")
        ]);

        CatalogSearch.Search(catalog, "peak").Should().ContainSingle().Which.Title.Should().Be("Peaky Blinders");
    }

    [Fact]
    public void Search_ShouldIgnoreAccents()
    {
        var catalog = CatalogBuilder.FromItems(
        [
            Item("1", "Ação Total")
        ]);

        CatalogSearch.Search(catalog, "acao").Should().ContainSingle().Which.Title.Should().Be("Ação Total");
    }

    [Fact]
    public void FilterByCategory_ShouldMatchIdOrName()
    {
        var catalog = CatalogBuilder.FromItems(
        [
            Item("1", "Movie", categoryId: "10", categoryName: "Filmes")
        ]);

        CatalogSearch.FilterByCategory(catalog, "Filmes").Should().ContainSingle();
        CatalogSearch.FilterByCategory(catalog, "10").Should().ContainSingle();
    }

    [Fact]
    public void FromItems_ShouldGenerateStats()
    {
        var catalog = CatalogBuilder.FromItems(
        [
            Item("1", "Live", MediaKind.Live),
            Item("2", "Movie", MediaKind.Movie),
            Item("3", "Series", MediaKind.Series),
            Item("4", "Episode", MediaKind.Episode),
            Item("5", "Unknown", MediaKind.Unknown)
        ]);

        catalog.Stats.Should().BeEquivalentTo(new CatalogStats
        {
            Total = 5,
            Live = 1,
            Movies = 1,
            Series = 1,
            Episodes = 1,
            Unknown = 1
        });
    }

    private static NormalizedMediaItem Item(
        string id,
        string title,
        MediaKind kind = MediaKind.Movie,
        string? categoryId = null,
        string? categoryName = null) =>
        new()
        {
            Id = id,
            Title = title,
            Kind = kind,
            CategoryId = categoryId,
            CategoryName = categoryName
        };
}
