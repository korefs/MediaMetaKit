using MediaMetaKit;

var m3uContent = """
    #EXTM3U
    #EXTINF:-1 tvg-id="globo.br" tvg-name="Globo RJ" tvg-logo="https://example.com/globo.png" group-title="Canais Abertos",Globo RJ
    https://example.com/live/globo/index.m3u8
    #EXTINF:-1 tvg-name="Mikaela (2025)" tvg-logo="https://example.com/poster.jpg" group-title="Filmes",Mikaela (2025)
    https://example.com/movie/user/pass/12345.mp4
    """;

var result = M3UParser.Parse(m3uContent);
var movies = CatalogSearch.FilterByKind(result.Catalog, MediaKind.Movie);

Console.WriteLine($"Items: {result.Catalog.Stats.Total}");
Console.WriteLine($"Movies: {movies.Count}");
Console.WriteLine($"Warnings: {result.Warnings.Count}");
