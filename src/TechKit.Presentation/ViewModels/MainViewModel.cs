using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TechKit.Core;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Kits;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Updates;
using TechKit.Presentation.Services;

namespace TechKit.Presentation.ViewModels;

/// <summary>
/// ViewModel principal da janela: catálogo filtrável, kits, verificação/aplicação de
/// atualizações, histórico de atividades/log e controle de instalações em andamento.
/// </summary>
public sealed partial class MainViewModel : ObservableObject
{
    private const int MaxActivities = 200;
    private const int MaxLogEntries = 200;

    private readonly CatalogData _catalog;
    private readonly IInstallationService _installationService;
    private readonly IUpdateService _updateService;
    private readonly ISystemEnvironment _environment;
    private readonly IDialogService _dialogs;
    private readonly IElevationService? _elevationService;
    private readonly IAppHost? _appHost;
    private readonly IOperationLog? _log;
    private readonly string _catalogDirectory;
    private readonly string _operationLogPath;
    private readonly Action<Action> _dispatch;
    private readonly IProgress<InstallProgress> _progress;
    private readonly List<CatalogItemViewModel> _allItems = [];
    private readonly Dictionary<string, CatalogItemViewModel> _itemsById = new(StringComparer.Ordinal);
    private CancellationTokenSource? _operationCts;

    public MainViewModel(
        CatalogData catalog,
        string catalogDirectory,
        IInstallationService installationService,
        IUpdateService updateService,
        ISystemEnvironment environment,
        IDialogService dialogs,
        string? operationLogPath = null,
        IElevationService? elevationService = null,
        IAppHost? appHost = null,
        IOperationLog? log = null,
        Action<Action>? dispatch = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(installationService);
        ArgumentNullException.ThrowIfNull(updateService);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(dialogs);

        _catalog = catalog;
        _installationService = installationService;
        _updateService = updateService;
        _environment = environment;
        _dialogs = dialogs;
        _elevationService = elevationService;
        _appHost = appHost;
        _log = log;
        _catalogDirectory = catalogDirectory ?? string.Empty;
        _operationLogPath = string.IsNullOrWhiteSpace(operationLogPath)
            ? AppPaths.OperationLogPath
            : operationLogPath;
        _dispatch = dispatch ?? (static action => action());
        _progress = new DispatchedProgress<InstallProgress>(HandleProgress, _dispatch);

        Categories = [];
        FilteredItems = [];
        Kits = [];
        Updates = [];
        Activities = [];
        Logs = [];

        BuildCatalog();
        BuildKits();
        BuildSummaries();

        IsElevated = _environment.IsAdministrator;
        StatusMessage = $"Catálogo carregado de {_catalogDirectory}.";
        ProgressText = string.Empty;

        SelectedCategory = Categories.Count > 0 ? Categories[0] : null;
        ApplyFilter();
    }

    /// <summary>Filtros de categoria; o primeiro item representa "Todas".</summary>
    public ObservableCollection<CategoryFilterViewModel> Categories { get; }

    /// <summary>Itens visíveis após categoria + busca.</summary>
    public ObservableCollection<CatalogItemViewModel> FilteredItems { get; }

    /// <summary>Kits (perfis) disponíveis no catálogo.</summary>
    public ObservableCollection<KitViewModel> Kits { get; }

    /// <summary>Atualizações reportadas pelo winget.</summary>
    public ObservableCollection<SoftwareUpdate> Updates { get; }

    /// <summary>Eventos da sessão atual (mais recentes primeiro).</summary>
    public ObservableCollection<ActivityEntry> Activities { get; }

    /// <summary>Linhas do log persistente JSONL (mais recentes primeiro).</summary>
    public ObservableCollection<LogEntryViewModel> Logs { get; }

    public string CatalogSummary { get; private set; } = string.Empty;

    public string RetiredSummary { get; private set; } = string.Empty;

    public string PrivilegeLabel => IsElevated ? "Administrador" : "Usuário padrão";

    public bool IsWindows => _environment.IsWindows;

    public string SelectedSummary => $"{SelectedCount} de {_allItems.Count} item(ns) selecionado(s).";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedSummary))]
    [NotifyCanExecuteChangedFor(nameof(InstallSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(ClearSelectionCommand))]
    private int selectedCount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PrivilegeLabel))]
    [NotifyCanExecuteChangedFor(nameof(RestartElevatedCommand))]
    private bool isElevated;

    [ObservableProperty]
    private bool isDryRun;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(InstallSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(InstallKitCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    [NotifyCanExecuteChangedFor(nameof(CheckUpdatesCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpgradeAllCommand))]
    [NotifyCanExecuteChangedFor(nameof(UpgradePackageCommand))]
    [NotifyCanExecuteChangedFor(nameof(RestartElevatedCommand))]
    [NotifyCanExecuteChangedFor(nameof(RefreshLogsCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private CategoryFilterViewModel? selectedCategory;

    [ObservableProperty]
    private string statusMessage = string.Empty;

    [ObservableProperty]
    private string progressText = string.Empty;

    [ObservableProperty]
    private string visibleSummary = string.Empty;

    [ObservableProperty]
    private string updatesSummary = "Clique em \"Verificar atualizações\" para consultar o winget.";

    /// <summary>Carrega o log persistente ao abrir a janela.</summary>
    public async Task InitializeAsync()
    {
        try
        {
            await LoadLogsAsync(CancellationToken.None);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            StatusMessage = $"Não foi possível carregar o histórico de operações: {ex.Message}";
        }
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    partial void OnSelectedCategoryChanged(CategoryFilterViewModel? value) => ApplyFilter();

    [RelayCommand(CanExecute = nameof(CanInstallSelected))]
    private Task InstallSelectedAsync()
    {
        var selected = _allItems
            .Where(static item => item.IsSelected)
            .Select(static item => item.Item)
            .ToList();
        if (selected.Count == 0)
        {
            return Task.CompletedTask;
        }

        return RunOperationAsync(async token =>
        {
            var options = CreateInstallOptions();
            var results = await _installationService.InstallItemsAsync(selected, options, token);
            await ApplyInstallResultsAsync(results, selected.Count, $"Instalação de {selected.Count} item(ns)", token);
        });
    }

    [RelayCommand(CanExecute = nameof(CanInstallKit))]
    private Task InstallKitAsync(KitViewModel? kit)
    {
        if (kit is null)
        {
            return Task.CompletedTask;
        }

        return RunOperationAsync(async token =>
        {
            var options = CreateInstallOptions();
            var result = await _installationService.InstallKitAsync(kit.Definition, options, token);
            await ApplyInstallResultsAsync(result.Results, kit.Definition.Items.Count, $"Kit {kit.Name}", token);
        });
    }

    [RelayCommand]
    private void SelectAllVisible()
    {
        foreach (var item in FilteredItems)
        {
            item.IsSelected = true;
        }

        UpdateSelectedCount();
    }

    [RelayCommand(CanExecute = nameof(CanClearSelection))]
    private void ClearSelection()
    {
        foreach (var item in _allItems)
        {
            item.IsSelected = false;
        }

        UpdateSelectedCount();
    }

    private bool CanClearSelection() => !IsBusy && SelectedCount > 0;

    [RelayCommand]
    private async Task OpenHomepageAsync(CatalogItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        try
        {
            _environment.OpenUrl(item.Homepage);
            StatusMessage = $"Site oficial de {item.Name} aberto no navegador.";
            AddActivity(item.Id, "Site oficial", item.Homepage);
        }
        catch (InvalidOperationException ex)
        {
            await _dialogs.ShowErrorAsync("Site oficial", ex.Message);
        }
    }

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

    private bool CanCancel() => IsBusy;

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
            await LoadLogsAsync(token);
            return;
        }

        var detail = string.IsNullOrWhiteSpace(result.ErrorMessage)
            ? string.Create(CultureInfo.InvariantCulture, $"Falha no winget (código {result.ExitCode}).")
            : result.ErrorMessage;
        await ReportFailureAsync("winget", "upgrade-all", result.ExitCode, stopwatch.Elapsed, detail, token);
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
                await LoadLogsAsync(token);
                return;
            }

            var error = string.IsNullOrWhiteSpace(result.ErrorMessage)
                ? string.Create(CultureInfo.InvariantCulture, $"Falha no winget (código {result.ExitCode}).")
                : result.ErrorMessage;
            await ReportFailureAsync(
                update.PackageId, "upgrade-package", result.ExitCode, stopwatch.Elapsed, error, token);
        });
    }

    private bool CanUpgradePackage(SoftwareUpdate? update) => !IsBusy && update is not null;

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

    private bool CanRun() => !IsBusy;

    [RelayCommand(CanExecute = nameof(CanRestartElevated))]
    private Task RestartElevatedAsync() => RunOperationAsync(async _ =>
    {
        if (_elevationService is null)
        {
            return;
        }

        var restarted = await _elevationService.RestartElevatedAsync();
        if (restarted)
        {
            _appHost?.Shutdown();
        }
        else
        {
            StatusMessage = "Não foi possível reiniciar como administrador (UAC cancelado ou não suportado).";
            AddActivity("sistema", "Elevação", "Reinício como administrador não autorizado.");
        }
    });

    private bool CanRestartElevated() =>
        !IsBusy && !IsElevated && _environment.IsWindows && _elevationService is not null;

    private bool CanInstallSelected() => !IsBusy && SelectedCount > 0;

    private bool CanInstallKit(KitViewModel? kit) => !IsBusy && kit is not null;

    private void BuildCatalog()
    {
        Categories.Add(new CategoryFilterViewModel(null, "Todas as categorias"));
        foreach (var category in _catalog.Categories)
        {
            Categories.Add(new CategoryFilterViewModel(category.Id, category.Name));
            foreach (var item in category.Items)
            {
                var viewModel = new CatalogItemViewModel(item, category.Id, category.Name);
                viewModel.PropertyChanged += OnItemPropertyChanged;
                _allItems.Add(viewModel);
                _itemsById[item.Id] = viewModel;
            }
        }
    }

    private void BuildKits()
    {
        foreach (var kit in _catalog.Kits)
        {
            var items = new List<CatalogItem>(kit.Items.Count);
            foreach (var itemId in kit.Items)
            {
                if (_catalog.TryGetItem(itemId, out var item))
                {
                    items.Add(item);
                }
            }

            Kits.Add(new KitViewModel(kit, items));
        }
    }

    private void BuildSummaries()
    {
        var wingetCount = _catalog.AllItems.Count(static item => !string.IsNullOrWhiteSpace(item.Winget));
        var chocoCount = _catalog.AllItems.Count(static item => !string.IsNullOrWhiteSpace(item.Choco));
        CatalogSummary = string.Create(
            CultureInfo.InvariantCulture,
            $"{_catalog.AllItems.Count} itens em {_catalog.Categories.Count} categorias · " +
            $"{_catalog.Kits.Count} kits · {wingetCount} winget · {chocoCount} Chocolatey");

        if (_catalog.Retired.Count == 0)
        {
            RetiredSummary = "Nenhum software descontinuado registrado no catálogo.";
        }
        else
        {
            var names = _catalog.Retired.Take(4).Select(static item => item.Name);
            var suffix = _catalog.Retired.Count > 4 ? ", ..." : string.Empty;
            RetiredSummary = string.Create(
                CultureInfo.InvariantCulture,
                $"{_catalog.Retired.Count} descontinuado(s) no histórico do catálogo: {string.Join(", ", names)}{suffix}");
        }
    }

    private void OnItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CatalogItemViewModel.IsSelected))
        {
            UpdateSelectedCount();
        }
    }

    private void UpdateSelectedCount() =>
        SelectedCount = _allItems.Count(static item => item.IsSelected);

    private void ApplyFilter()
    {
        var term = SearchText.Trim();
        var categoryId = SelectedCategory?.Id;
        var matches = _allItems
            .Where(item =>
                (categoryId is null || string.Equals(item.CategoryId, categoryId, StringComparison.Ordinal))
                && (term.Length == 0 || item.Matches(term)))
            .ToList();

        RunOnUi(() =>
        {
            FilteredItems.Clear();
            foreach (var item in matches)
            {
                FilteredItems.Add(item);
            }

            VisibleSummary = string.Create(
                CultureInfo.InvariantCulture,
                $"{FilteredItems.Count} de {_allItems.Count} item(ns) exibido(s).");
        });
    }

    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Falhas em comandos da UI são exibidas ao usuário em vez de encerrar o aplicativo.")]
    private async Task RunOperationAsync(Func<CancellationToken, Task> operation)
    {
        if (IsBusy)
        {
            return;
        }

        using var cts = new CancellationTokenSource();
        _operationCts = cts;
        IsBusy = true;
        ProgressText = "Trabalhando...";

        try
        {
            await operation(cts.Token);
        }
        catch (OperationCanceledException)
        {
            StatusMessage = "Operação cancelada.";
            AddActivity("sistema", "Cancelado", "Operação cancelada pelo usuário.");
        }
        catch (Exception ex)
        {
            StatusMessage = $"Erro: {ex.Message}";
            AddActivity("sistema", "Erro", ex.Message);
            await _dialogs.ShowErrorAsync("TechKit", ex.Message);
        }
        finally
        {
            _operationCts = null;
            ProgressText = string.Empty;
            IsBusy = false;
        }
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
        string context,
        CancellationToken cancellationToken)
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
        await LoadLogsAsync(cancellationToken);

        if (failed > 0)
        {
            await _dialogs.ShowErrorAsync("Falha na instalação", string.Join('\n', failures));
        }
    }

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
            await LoadLogsAsync(token);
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
            await LoadLogsAsync(token);
            await _dialogs.ShowInfoAsync("Atualizações", ex.Message);
        }
    }

    private async Task ReportFailureAsync(
        string target,
        string operation,
        int? exitCode,
        TimeSpan duration,
        string detail,
        CancellationToken cancellationToken)
    {
        StatusMessage = $"Falha: {detail}";
        AddActivity(target, "Falha", detail);
        RecordLog(operation, target, OperationOutcome.Failed, exitCode, duration, detail);
        await LoadLogsAsync(cancellationToken);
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

    private void AddActivity(string target, string phase, string message)
    {
        var entry = new ActivityEntry(
            DateTimeOffset.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture),
            target,
            phase,
            message);
        RunOnUi(() =>
        {
            Activities.Insert(0, entry);
            while (Activities.Count > MaxActivities)
            {
                Activities.RemoveAt(Activities.Count - 1);
            }
        });
    }

    private void RunOnUi(Action action) => _dispatch(action);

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
