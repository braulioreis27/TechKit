using TechKit.Core.Logging;

namespace TechKit.Core.Tests;

public sealed class OperationLogReaderTests
{
    [Fact]
    public async Task ReadsLastEntriesChronologicallyAndSkipsCorruptedLines()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "operations.jsonl");
        var first = Entry("app-a", OperationOutcome.Succeeded);
        var second = Entry("app-b", OperationOutcome.Failed);
        var third = Entry("app-c", OperationOutcome.Skipped);

        using (var log = new JsonLinesOperationLog(file))
        {
            log.Record(first);
            log.Record(second);
            log.Record(third);
        }

        await File.AppendAllTextAsync(file, "{linha-corrompida\n");

        var entries = await OperationLogReader.ReadRecentAsync(file, maxEntries: 2);

        Assert.Equal(2, entries.Count);
        Assert.Equal("app-b", entries[0].Target);
        Assert.Equal(OperationOutcome.Failed, entries[0].Outcome);
        Assert.Equal("app-c", entries[1].Target);
        Assert.Equal(OperationOutcome.Skipped, entries[1].Outcome);

        var all = await OperationLogReader.ReadRecentAsync(file, maxEntries: 10);
        Assert.Equal(3, all.Count);
        Assert.Equal("app-a", all[0].Target);
    }

    [Fact]
    public async Task ReadsWhileWriterHandleIsOpen()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "operations.jsonl");
        using var log = new JsonLinesOperationLog(file);
        log.Record(new OperationLogEntry(
            DateTimeOffset.UnixEpoch, "install", "aberto", OperationOutcome.Succeeded, 0,
            TimeSpan.FromSeconds(1), "ok"));

        var entries = await OperationLogReader.ReadRecentAsync(file);

        var entry = Assert.Single(entries);
        Assert.Equal("aberto", entry.Target);
        Assert.Equal(OperationOutcome.Succeeded, entry.Outcome);
    }

    [Fact]
    public async Task MissingFileReturnsEmpty()
    {
        var missing = Path.Combine(Path.GetTempPath(), "techkit-missing-" + Guid.NewGuid().ToString("N") + ".jsonl");

        var entries = await OperationLogReader.ReadRecentAsync(missing);

        Assert.Empty(entries);
    }

    [Fact]
    public async Task RejectsNonPositiveLimit()
    {
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => OperationLogReader.ReadRecentAsync("qualquer.jsonl", maxEntries: 0));
    }

    private static OperationLogEntry Entry(string target, OperationOutcome outcome) =>
        new(DateTimeOffset.UnixEpoch, "install", target, outcome, outcome == OperationOutcome.Succeeded ? 0 : 1, TimeSpan.FromSeconds(1), "detalhe");
}
