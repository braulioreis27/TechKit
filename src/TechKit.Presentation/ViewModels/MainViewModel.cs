using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using TechKit.Core;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Kits;
using TechKit.Core.Logging;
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
    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Falha ao carregar o histórico não pode impedir a abertura da janela.")]
    public async Task InitializeAsync()
    {
        try
        {
            await LoadLogsAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            StatusMessage = $"Não foi possível carregar o histórico de operações: {ex.Message}";
        }
    }

    partial void OnSearchTextChanged(string value) => ApplyFilter();

    partial void OnSelectedCategoryChanged(CategoryFilterViewModel? value) => ApplyFilter();

    private bool CanRun() => !IsBusy;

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
            var missing = new List<string>();
            foreach (var itemId in kit.Items)
            {
                if (_catalog.TryGetItem(itemId, out var item))
                {
                    items.Add(item);
                }
                else
                {
                    missing.Add(itemId);
                }
            }

            Kits.Add(new KitViewModel(kit, items, missing));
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
}
