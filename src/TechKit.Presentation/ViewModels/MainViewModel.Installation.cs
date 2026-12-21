using System.Globalization;
using CommunityToolkit.Mvvm.Input;
using TechKit.Core.Installation;
using TechKit.Core.Logging;

namespace TechKit.Presentation.ViewModels;

public sealed partial class MainViewModel
{
    private bool CanCancel() => IsBusy;

    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void Cancel()
    {
        if (_operationCts is null)
        {
            return;
        }

        StatusMessage = "Cancelando operação...";
        _operationCts.Cancel();
    }

    private InstallOptions CreateInstallOptions() => new()
    {
        DryRun = IsDryRun,
        ConfirmAsync = (confirmation, token) => _dialogs.ConfirmAsync(confirmation, token),
        Progress = _progress,
    };

    private void HandleProgress(InstallProgress progress)
    {
        ProgressText = progress.Message;
        if (_itemsById.TryGetValue(progress.ItemId, out var item))
        {
            item.Status = PhaseStatus(progress.Phase);
            item.StatusDetail = progress.Message;
        }

        if (progress.Phase is InstallPhase.AwaitingConfirmation
            or InstallPhase.Downloading
            or InstallPhase.Verifying
            or InstallPhase.Running
            or InstallPhase.OpeningSite)
        {
            AddActivity(progress.ItemId, PhaseLabel(progress.Phase), progress.Message);
        }
    }

    private async Task ApplyInstallResultsAsync(
        IReadOnlyList<InstallResult> results,
        int total,
        string context)
    {
        var succeeded = 0;
        var failed = 0;
        var skipped = 0;
        var cancelled = 0;
        var failures = new List<string>();

        foreach (var result in results)
        {
            var (status, outcome) = result.Outcome switch
            {
                OperationOutcome.Succeeded => ("Instalado", OperationOutcome.Succeeded),
                OperationOutcome.Failed => ("Falha", OperationOutcome.Failed),
                OperationOutcome.Skipped => ("Simulado", OperationOutcome.Skipped),
                OperationOutcome.Cancelled => ("Cancelado", OperationOutcome.Cancelled),
                _ => (result.Outcome.ToString(), result.Outcome),
            };

            RunOnUi(() =>
            {
                if (_itemsById.TryGetValue(result.Item.Id, out var item))
                {
                    item.Status = status;
                    item.StatusDetail = result.Detail;
                }
            });
            AddActivity(result.Item.Id, status, result.Detail);

            switch (outcome)
            {
                case OperationOutcome.Succeeded:
                    succeeded++;
                    break;
                case OperationOutcome.Failed:
                    failed++;
                    failures.Add($"{result.Item.Name}: {result.Detail}");
                    break;
                case OperationOutcome.Skipped:
                    skipped++;
                    break;
                case OperationOutcome.Cancelled:
                    cancelled++;
                    break;
            }
        }

        var notExecuted = Math.Max(0, total - results.Count);
        var summary = string.Create(
            CultureInfo.InvariantCulture,
            $"{context}: {succeeded} concluído(s), {failed} com falha(s), {skipped} simulado(s), " +
            $"{cancelled} cancelado(s), {notExecuted} não executado(s) de {total}.");
        StatusMessage = summary;
        AddActivity("resumo", "Resumo", summary);
        await LoadLogsAsync(CancellationToken.None);

        if (failed > 0)
        {
            await _dialogs.ShowErrorAsync("Falha na instalação", string.Join('\n', failures));
        }
    }

    private static string PhaseStatus(InstallPhase phase) =>
        phase switch
        {
            InstallPhase.Resolving => "Resolvendo",
            InstallPhase.AwaitingConfirmation => "Confirmando",
            InstallPhase.Downloading => "Baixando",
            InstallPhase.Verifying => "Verificando",
            InstallPhase.Running => "Executando",
            InstallPhase.OpeningSite => "Abrindo site",
            InstallPhase.Completed => "Concluído",
            InstallPhase.Failed => "Falha",
            _ => phase.ToString(),
        };

    private static string PhaseLabel(InstallPhase phase) =>
        phase switch
        {
            InstallPhase.AwaitingConfirmation => "Confirmação",
            InstallPhase.Downloading => "Download",
            InstallPhase.Verifying => "Verificação",
            InstallPhase.Running => "Execução",
            InstallPhase.OpeningSite => "Site oficial",
            _ => phase.ToString(),
        };
}
