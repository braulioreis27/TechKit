using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TechKit.Core.Logging;

/// <summary>Lê registros previamente gravados em JSONL.</summary>
public static class OperationLogReader
{
    private static readonly JsonSerializerOptions ReadOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() },
    };

    /// <summary>Retorna os últimos <paramref name="maxEntries"/> registros válidos, em ordem cronológica.</summary>
    public static async Task<IReadOnlyList<OperationLogEntry>> ReadRecentAsync(
        string filePath,
        int maxEntries = 200,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (maxEntries <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxEntries), "Limite deve ser positivo.");
        }

        if (!File.Exists(filePath))
        {
            return [];
        }

        FileStream stream;
        try
        {
            stream = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete);
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            return [];
        }

        var entries = new Queue<OperationLogEntry>(maxEntries);
        await using (stream.ConfigureAwait(false))
        using (var reader = new StreamReader(stream, Encoding.UTF8))
        {
            while (await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false) is { } line)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                OperationLogEntry? entry;
                try
                {
                    entry = JsonSerializer.Deserialize<OperationLogEntry>(line, ReadOptions);
                }
                catch (JsonException)
                {
                    // Linha corrompida (ex.: escrita interrompida) é ignorada para não perder o restante.
                    continue;
                }

                if (entry is null)
                {
                    continue;
                }

                if (entries.Count == maxEntries)
                {
                    entries.Dequeue();
                }

                entries.Enqueue(entry);
            }
        }

        return [.. entries];
    }
}
