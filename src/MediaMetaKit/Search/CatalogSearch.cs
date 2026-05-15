using System.Globalization;
using System.Text;

namespace MediaMetaKit;

public static class CatalogSearch
{
    public static IReadOnlyList<NormalizedMediaItem> Search(NormalizedCatalog catalog, string query)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(query);

        var normalizedQuery = Normalize(query);
        if (normalizedQuery.Length == 0)
        {
            return Array.Empty<NormalizedMediaItem>();
        }

        return catalog.Items
            .Where(item => Contains(item.Title, normalizedQuery) ||
                Contains(item.OriginalTitle, normalizedQuery) ||
                Contains(item.EpisodeTitle, normalizedQuery) ||
                Contains(item.CategoryName, normalizedQuery) ||
                Contains(item.GroupTitle, normalizedQuery))
            .ToArray();
    }

    public static IReadOnlyList<NormalizedMediaItem> FilterByKind(NormalizedCatalog catalog, MediaKind kind)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        return catalog.Items.Where(item => item.Kind == kind).ToArray();
    }

    public static IReadOnlyList<NormalizedMediaItem> FilterByCategory(NormalizedCatalog catalog, string categoryIdOrName)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(categoryIdOrName);

        return catalog.Items
            .Where(item =>
                string.Equals(item.CategoryId, categoryIdOrName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.CategoryName, categoryIdOrName, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(item.GroupTitle, categoryIdOrName, StringComparison.OrdinalIgnoreCase))
            .ToArray();
    }

    private static bool Contains(string? value, string normalizedQuery) =>
        !string.IsNullOrWhiteSpace(value) && Normalize(value).Contains(normalizedQuery, StringComparison.Ordinal);

    private static string Normalize(string value)
    {
        var formD = value.Normalize(NormalizationForm.FormD);
        var builder = new StringBuilder(formD.Length);

        foreach (var c in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                builder.Append(char.ToUpperInvariant(c));
            }
        }

        return builder.ToString().Normalize(NormalizationForm.FormC).Trim();
    }
}
