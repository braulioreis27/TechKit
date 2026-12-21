using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using TechKit.Core.Logging;

namespace TechKit.Presentation.ViewModels;

public sealed partial class MainViewModel
{
    [RelayCommand(CanExecute = nameof(CanRun))]
    private Task RefreshLogsAsync() => RunOperationAsync(async token =>
    {
        await LoadLogsAsync(token);
        StatusMessage = Logs.Count == 0
            ? "Nenhum registro de operação encontrado."
            : string.Create(
                CultureInfo.InvariantCulture,
                $"{Logs.Count} registro(s) de operação carregado(s).");
    });

    private async Task LoadLogsAsync(CancellationToken token)
    {
        var entries = await OperationLogReader
            .ReadRecentAsync(_operationLogPath, MaxLogEntries, token);
        var rows = entries.Reverse().Select(LogEntryViewModel.FromEntry).ToList();

        RunOnUi(() =>
        {
            Logs.Clear();
            foreach (var row in rows)
            {
                Logs.Add(row);
            }
        });
    }
}
