using System.Security.Cryptography;
using System.Text.Json;

namespace TechKit.Core.Logging;

/// <summary>Situação final de uma operação registrada no log.</summary>
public enum OperationOutcome
{
    /// <summary>Operação concluída com sucesso.</summary>
    Succeeded,

    /// <summary>Operação falhou.</summary>
    Failed,

    /// <summary>Operação apenas planejada (simulação) ou pulada.</summary>
    Skipped,

    /// <summary>Operação cancelada pelo usuário.</summary>
    Cancelled,
}

/// <summary>Registro estruturado de uma operação de instalação/verificação.</summary>
public sealed record OperationLogEntry(
    DateTimeOffset Timestamp,
    string Operation,
    string Target,
    OperationOutcome Outcome,
    int? ExitCode,
    TimeSpan Duration,
    string? Detail = null);

/// <summary>Destino de registros de operação (memória, arquivo JSONL ou agregador).</summary>
public interface IOperationLog
{
    void Record(OperationLogEntry entry);
}

/// <summary>Log em memória, útil para UI e testes.</summary>
public sealed class InMemoryOperationLog : IOperationLog
{
    private readonly List<OperationLogEntry> _entries = [];
    private readonly Lock _gate = new();

    public IReadOnlyList<OperationLogEntry> Entries
    {
        get
        {
            lock (_gate)
            {
                return [.. _entries];
            }
        }
    }

    public void Record(OperationLogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        lock (_gate)
        {
            _entries.Add(entry);
        }
    }
}

/// <summary>Grava cada operação como uma linha JSON (JSONL) em disco, com flush imediato.</summary>
public sealed class JsonLinesOperationLog : IOperationLog, IDisposable
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = false,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() },
    };

    private readonly Lock _gate = new();
    private readonly StreamWriter _writer;

    public JsonLinesOperationLog(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        _writer = new StreamWriter(
            new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.Read),
            System.Text.Encoding.UTF8)
        {
            AutoFlush = true,
        };
    }

    public void Record(OperationLogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        var line = JsonSerializer.Serialize(entry, SerializerOptions);
        lock (_gate)
        {
            _writer.WriteLine(line);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _writer.Dispose();
        }
    }
}

/// <summary>Encaminha cada registro para vários destinos.</summary>
public sealed class CompositeOperationLog : IOperationLog
{
    private readonly IReadOnlyList<IOperationLog> _logs;

    public CompositeOperationLog(params IOperationLog[] logs)
    {
        ArgumentNullException.ThrowIfNull(logs);
        _logs = logs;
    }

    public void Record(OperationLogEntry entry)
    {
        foreach (var log in _logs)
        {
            log.Record(entry);
        }
    }
}
