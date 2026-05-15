namespace MediaMetaKit;

public static class CatalogBuilder
{
    public static NormalizedCatalog FromItems(IEnumerable<NormalizedMediaItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);

        var materialized = items as IReadOnlyList<NormalizedMediaItem> ?? items.ToArray();

        return new NormalizedCatalog
        {
            Items = materialized,
            Categories = BuildCategories(materialized),
            Stats = new CatalogStats
            {
                Total = materialized.Count,
                Live = materialized.Count(item => item.Kind == MediaKind.Live),
                Movies = materialized.Count(item => item.Kind == MediaKind.Movie),
                Series = materialized.Count(item => item.Kind == MediaKind.Series),
                Episodes = materialized.Count(item => item.Kind == MediaKind.Episode),
                Unknown = materialized.Count(item => item.Kind == MediaKind.Unknown)
            }
        };
    }

    private static IReadOnlyList<MediaCategory> BuildCategories(IReadOnlyList<NormalizedMediaItem> items)
    {
        var categories = new Dictionary<string, MediaCategory>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items)
        {
            var id = FirstNonWhiteSpace(item.CategoryId, item.CategoryName, item.GroupTitle);
            var name = FirstNonWhiteSpace(item.CategoryName, item.GroupTitle, item.CategoryId);

            if (id is null || name is null || categories.ContainsKey(id))
            {
                continue;
            }

            categories[id] = new MediaCategory
            {
                Id = id,
                Name = name,
                Kind = item.Kind == MediaKind.Unknown ? null : item.Kind
            };
        }

        return categories.Values.ToArray();
    }

    private static string? FirstNonWhiteSpace(params string?[] values) =>
        values.FirstOrDefault(value => !string.IsNullOrWhiteSpace(value));
}
