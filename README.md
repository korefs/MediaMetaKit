# MediaMetaKit

[![CI](https://github.com/example/MediaMetaKit/actions/workflows/ci.yml/badge.svg)](https://github.com/example/MediaMetaKit/actions/workflows/ci.yml)

A .NET toolkit for parsing, normalizing and searching media catalogs from M3U, Xtream-like APIs and custom sources.

MediaMetaKit is designed for legitimate media catalogs, personal libraries, internal platforms, educational projects and private streaming systems. It does not provide content, credentials, stream discovery or any tooling intended to bypass rights or access controls.

## Installation

```bash
dotnet add package MediaMetaKit
```

## M3U usage

```csharp
using MediaMetaKit;

var result = M3UParser.Parse(m3uContent);

var items = result.Catalog.Items;
var warnings = result.Warnings;
var movies = CatalogSearch.FilterByKind(result.Catalog, MediaKind.Movie);
var search = CatalogSearch.Search(result.Catalog, "mikaela");
```

Example input:

```m3u
#EXTM3U
#EXTINF:-1 tvg-id="globo.br" tvg-name="Globo RJ" tvg-logo="https://example.com/globo.png" group-title="Canais Abertos",Globo RJ
https://example.com/live/globo/index.m3u8

#EXTINF:-1 tvg-name="Mikaela (2025)" tvg-logo="https://example.com/poster.jpg" group-title="Filmes",Mikaela (2025)
https://example.com/movie/user/pass/12345.mp4
```

The parser is tolerant: malformed entries are skipped or partially parsed when possible, and diagnostics are returned as `MediaParseWarning` values.

## Xtream-like usage

```csharp
using MediaMetaKit;

var items = XtreamNormalizer.NormalizeItems(json);
var catalog = CatalogBuilder.FromItems(items);
var series = CatalogSearch.FilterByKind(catalog, MediaKind.Series);
```

Example movie input:

```json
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
```

## Features

- Unified `NormalizedMediaItem` model for live channels, movies, series and episodes.
- M3U/M3U8 parsing with `#EXTINF` attributes, duration, title and URL association.
- Unknown M3U attribute preservation in metadata.
- Xtream-like JSON normalization with `System.Text.Json`.
- Media kind detection heuristics.
- Title cleanup, year extraction and episode pattern parsing.
- Case-insensitive and accent-insensitive catalog search.
- Catalog statistics and category extraction.

## Limitations

- Media kind detection is heuristic and should be treated as a best effort signal.
- The library does not validate whether stream URLs are reachable or licensed.
- Xtream-like support focuses on common `player_api` shapes and intentionally avoids client/auth behavior.
- No database or index is included in the MVP.

## Roadmap

- Additional JSON normalization hooks for custom catalog schemas.
- Optional streaming parser APIs for very large playlists.
- Better culture-aware title normalization.
- SourceLink and symbol package publishing.
- More benchmark scenarios.

## Legitimate use

Use MediaMetaKit only with catalogs and media sources you own, operate, are authorized to access, or are legally allowed to process. The project is metadata tooling for legitimate catalogs; it is not a piracy tool and does not include stream scraping, credential handling or content acquisition features.
