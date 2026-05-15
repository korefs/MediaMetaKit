using System.Text.Json.Serialization;

namespace MediaMetaKit;

public sealed record XtreamMovieDto
{
    public int? Num { get; init; }

    public string? Name { get; init; }

    public string? Title { get; init; }

    public string? Year { get; init; }

    [JsonPropertyName("stream_type")]
    public string? StreamType { get; init; }

    [JsonPropertyName("stream_id")]
    public int? StreamId { get; init; }

    [JsonPropertyName("stream_icon")]
    public string? StreamIcon { get; init; }

    public double? Rating { get; init; }

    public string? Added { get; init; }

    [JsonPropertyName("category_id")]
    public string? CategoryId { get; init; }

    [JsonPropertyName("container_extension")]
    public string? ContainerExtension { get; init; }
}
