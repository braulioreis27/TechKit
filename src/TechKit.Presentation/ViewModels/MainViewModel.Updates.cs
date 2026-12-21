using System.Diagnostics;
using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using TechKit.Core.Logging;
using TechKit.Core.Updates;

namespace TechKit.Presentation.ViewModels;

public sealed partial class MainViewModel
{
    [RelayCommand(CanExecute = nameof(CanRun))]
    private Task CheckUpdatesAsync() => RunOperationAsync(LoadUpdatesAsync);

    [RelayCommand(CanExecute = nameof(CanRun))]
    private Task UpgradeAllAsync() => RunOperationAsync(async token =>
    {
        var confirmed = await _dialogs.ConfirmActionAsync(
            "Atualizar todos os pacotes",
            "Executar 'winget upgrade --all' agora? Isso atualiza todos os pacotes reconhecidos pelo winget.");
        if (!confirmed)
        {
            AddActivity("winget", "Cancelado", "Atualização em massa não confirmada.");
            return;
        }

        var stopwatch = Stopwatch.StartNew();
        var result = await _updateService.UpgradeAllAsync(token);
        stopwatch.Stop();

        if (result.Succeeded)
        {
            RunOnUi(() =>
            {
                Updates.Clear();
                UpdatesSummary = "Atualizações aplicadas. Verifique novamente para confirmar.";
            });
            StatusMessage = "Pacotes atualizados via winget.";
            AddActivity("winget", "Atualizado", "winget upgrade --all concluído.");
            RecordLog(
                "upgrade-all", "winget", OperationOutcome.Succeeded, result.ExitCode, stopwatch.Elapsed,
                "winget upgrade --all concluído.");
            await LoadLogsAsync(CancellationToken.None);
            return;
        }

        var detail = string.IsNullOrWhiteSpace(result.ErrorMessage)
            ? string.Create(CultureInfo.InvariantCulture, $"Falha no winget (código {result.ExitCode}).")
            : result.ErrorMessage;
        await ReportFailureAsync("winget", "upgrade-all", result.ExitCode, stopwatch.Elapsed, detail);
    });

    [RelayCommand(CanExecute = nameof(CanUpgradePackage))]
    private Task UpgradePackageAsync(SoftwareUpdate? update)
    {
        if (update is null)
        {
            return Task.CompletedTask;
        }

        return RunOperationAsync(async token =>
        {
            var confirmed = await _dialogs.ConfirmActionAsync(
                "Atualizar pacote",
                $"Atualizar '{update.Name}' ({update.PackageId}) de {update.CurrentVersion} para {update.AvailableVersion}?");
            if (!confirmed)
            {
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            var result = await _updateService.UpgradePackageAsync(update.PackageId, token);
            stopwatch.Stop();

            if (result.Succeeded)
            {
                RunOnUi(() =>
                {
                    Updates.Remove(update);
                    UpdateUpdatesSummary();
                });
                var detail = $"{update.Name} atualizado para {update.AvailableVersion}.";
                StatusMessage = detail;
                AddActivity(update.PackageId, "Atualizado", detail);
                RecordLog(
                    "upgrade-package", update.PackageId, OperationOutcome.Succeeded, result.ExitCode,
                    stopwatch.Elapsed, detail);
                await LoadLogsAsync(CancellationToken.None);
                return;
            }

            var error = string.IsNullOrWhiteSpace(result.ErrorMessage)
                ? string.Create(CultureInfo.InvariantCulture, $"Falha no winget (código {result.ExitCode}).")
                : result.ErrorMessage;
            await ReportFailureAsync(
                update.PackageId, "upgrade-package", result.ExitCode, stopwatch.Elapsed, error);
        });
    }

    private bool CanUpgradePackage(SoftwareUpdate? update) => !IsBusy && update is not null;

    private async Task LoadUpdatesAsync(CancellationToken token)
    {
        var stopwatch = Stopwatch.StartNew();
        try
        {
            var updates = await _updateService.CheckUpdatesAsync(token);
            stopwatch.Stop();

            RunOnUi(() =>
            {
                Updates.Clear();
                foreach (var update in updates)
                {
                    Updates.Add(update);
                }

                UpdatesSummary = updates.Count == 0
                    ? "Nenhuma atualização disponível."
                    : string.Create(
                        CultureInfo.InvariantCulture,
                        $"{updates.Count} atualização(ões) disponível(is).");
            });
            StatusMessage = UpdatesSummary;
            AddActivity("winget", "Atualizações", $"Verificação concluída: {updates.Count} atualização(ões).");
            RecordLog(
                "updates-check", "winget", OperationOutcome.Succeeded, 0, stopwatch.Elapsed,
                $"Verificação concluída: {updates.Count} atualização(ões).");
            await LoadLogsAsync(CancellationToken.None);
        }
        catch (InvalidOperationException ex)
        {
            stopwatch.Stop();
            RunOnUi(() =>
            {
                Updates.Clear();
                UpdatesSummary = ex.Message;
            });
            StatusMessage = ex.Message;
            AddActivity("winget", "Atualizações", ex.Message);
            RecordLog(
                "updates-check", "winget", OperationOutcome.Skipped, null, stopwatch.Elapsed, ex.Message);
            await LoadLogsAsync(CancellationToken.None);
            await _dialogs.ShowInfoAsync("Atualizações", ex.Message);
        }
    }

    private async Task ReportFailureAsync(
        string target,
        string operation,
        int? exitCode,
        TimeSpan duration,
        string detail)
    {
        StatusMessage = $"Falha: {detail}";
        AddActivity(target, "Falha", detail);
        RecordLog(operation, target, OperationOutcome.Failed, exitCode, duration, detail);
        await LoadLogsAsync(CancellationToken.None);
        await _dialogs.ShowErrorAsync("Atualizações", detail);
    }

    private void RecordLog(
        string operation,
        string target,
        OperationOutcome outcome,
        int? exitCode,
        TimeSpan duration,
        string detail)
    {
        _log?.Record(
            new OperationLogEntry(
                DateTimeOffset.UtcNow,
                operation,
                target,
                outcome,
                exitCode,
                duration,
                detail));
    }

    private void UpdateUpdatesSummary()
    {
        UpdatesSummary = Updates.Count == 0
            ? "Nenhuma atualização disponível."
            : string.Create(
                CultureInfo.InvariantCulture,
                $"{Updates.Count} atualização(ões) disponível(is).");
    }
}
