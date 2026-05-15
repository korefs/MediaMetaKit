using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using MediaMetaKit;

BenchmarkRunner.Run<M3UParserBenchmarks>();

[MemoryDiagnoser]
public class M3UParserBenchmarks
{
    private readonly string content = string.Join(Environment.NewLine, Enumerable.Range(0, 1_000).Select(index => $"""
        #EXTINF:-1 tvg-id="channel-{index}" tvg-name="Channel {index}" group-title="Canais",Channel {index}
        https://example.com/live/channel-{index}/index.m3u8
        """));

    [Benchmark]
    public MediaParseResult ParseM3U() => M3UParser.Parse(content);
}
