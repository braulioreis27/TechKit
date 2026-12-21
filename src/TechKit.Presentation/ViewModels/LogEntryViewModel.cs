using System.Globalization;
using TechKit.Core.Logging;

namespace TechKit.Presentation.ViewModels;

/// <summary>Linha formatada da aba Log a partir de <see cref="OperationLogEntry"/>.</summary>
public sealed record LogEntryViewModel(
    string Time,
    string Operation,
    string Target,
    string Outcome,
    string ExitCode,
    string Duration,
    string Detail)
{
    public static LogEntryViewModel FromEntry(OperationLogEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new LogEntryViewModel(
            entry.Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
            entry.Operation,
            entry.Target,
            entry.Outcome switch
            {
                OperationOutcome.Succeeded => "Sucesso",
                OperationOutcome.Failed => "Falha",
                OperationOutcome.Skipped => "Simulado",
                OperationOutcome.Cancelled => "Cancelado",
                _ => entry.Outcome.ToString(),
            },
            entry.ExitCode?.ToString(CultureInfo.InvariantCulture) ?? "-",
            string.Create(CultureInfo.InvariantCulture, $"{entry.Duration.TotalSeconds:0.00} s"),
            entry.Detail ?? string.Empty);
    }
}

/// <summary>Encaminha progresso para o dispatcher da UI (ou direto em testes).</summary>
internal sealed class DispatchedProgress<T> : IProgress<T>
{
    private readonly Action<T> _handler;
    private readonly Action<Action> _dispatch;

    public DispatchedProgress(Action<T> handler, Action<Action> dispatch)
    {
        _handler = handler;
        _dispatch = dispatch;
    }

    public void Report(T value) => _dispatch(() => _handler(value));
}
