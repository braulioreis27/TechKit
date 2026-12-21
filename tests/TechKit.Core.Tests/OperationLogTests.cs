using System.Text.Json;
using System.Text.Json.Serialization;
using TechKit.Core.Logging;

namespace TechKit.Core.Tests;

public sealed class OperationLogTests
{
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        Converters = { new JsonStringEnumConverter() },
    };

    [Fact]
    public void InMemoryLogStoresEntries()
    {
        var log = new InMemoryOperationLog();
        var entry = new OperationLogEntry(
            DateTimeOffset.UnixEpoch,
            "install",
            "app",
            OperationOutcome.Succeeded,
            0,
            TimeSpan.FromSeconds(2),
            "ok");

        log.Record(entry);

        Assert.Equal([entry], log.Entries);
    }

    [Fact]
    public void CompositeLogForwardsToAllTargets()
    {
        var first = new InMemoryOperationLog();
        var second = new InMemoryOperationLog();
        var composite = new CompositeOperationLog(first, second);
        var entry = new OperationLogEntry(
            DateTimeOffset.UnixEpoch, "install", "app", OperationOutcome.Failed, 1, TimeSpan.Zero, "erro");

        composite.Record(entry);

        Assert.Single(first.Entries);
        Assert.Single(second.Entries);
    }

    [Fact]
    public void JsonLinesLogWritesStructuredLines()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "logs", "operations.jsonl");
        var entry = new OperationLogEntry(
            DateTimeOffset.UnixEpoch,
            "install",
            "app",
            OperationOutcome.Succeeded,
            0,
            TimeSpan.FromMilliseconds(1500),
            "ok");

        using (var log = new JsonLinesOperationLog(file))
        {
            log.Record(entry);
            log.Record(entry with { Target = "outro" });
        }

        var lines = File.ReadAllLines(file);
        Assert.Equal(2, lines.Length);
        Assert.Contains("\"Outcome\":\"Succeeded\"", lines[0], StringComparison.Ordinal);

        var parsed = JsonSerializer.Deserialize<OperationLogEntry>(lines[0], ReadOptions);
        Assert.NotNull(parsed);
        Assert.Equal("install", parsed!.Operation);
        Assert.Equal("app", parsed.Target);
        Assert.Equal(OperationOutcome.Succeeded, parsed.Outcome);
    }
}
