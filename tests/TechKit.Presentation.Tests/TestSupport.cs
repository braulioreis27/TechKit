using TechKit.Core;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Logging;
using TechKit.Core.Kits;
using TechKit.Core.Updates;
using TechKit.Presentation.Services;
using TechKit.Presentation.ViewModels;

namespace TechKit.Presentation.Tests;

internal sealed class FakeInstallationService : IInstallationService
{
    public InstallOptions? LastOptions { get; private set; }

    public IReadOnlyList<CatalogItem> LastItems { get; private set; } = [];

    public KitDefinition? LastKit { get; private set; }

    public Func<CatalogItem, InstallOptions, CancellationToken, Task<InstallResult>>? ItemHandler { get; set; }

    public Func<IReadOnlyList<CatalogItem>, InstallOptions, CancellationToken, Task<IReadOnlyList<InstallResult>>>? ItemsHandler { get; set; }

    public Func<KitDefinition, InstallOptions, CancellationToken, Task<KitInstallResult>>? KitHandler { get; set; }

    public Task<InstallResult> InstallItemAsync(
        CatalogItem item,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        LastOptions = options;
        LastItems = [item];
        return ItemHandler is null
            ? Task.FromResult(new InstallResult(item, null, OperationOutcome.Succeeded, 0, "Instalado."))
            : ItemHandler(item, options, cancellationToken);
    }

    public Task<KitInstallResult> InstallKitAsync(
        KitDefinition kit,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        LastOptions = options;
        LastKit = kit;
        if (KitHandler is not null)
        {
            return KitHandler(kit, options, cancellationToken);
        }

        var results = kit.Items
            .Select(id => new InstallResult(
                new CatalogItem { Id = id, Name = id, Homepage = "https://example.com/" + id },
                null,
                OperationOutcome.Succeeded,
                0,
                "Instalado."))
            .ToList();
        return Task.FromResult(new KitInstallResult(kit.Id, results));
    }

    public Task<IReadOnlyList<InstallResult>> InstallItemsAsync(
        IEnumerable<CatalogItem> items,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        LastOptions = options;
        var list = items.ToList();
        LastItems = list;
        if (ItemsHandler is not null)
        {
            return ItemsHandler(list, options, cancellationToken);
        }

        IReadOnlyList<InstallResult> results = list
            .Select(item => new InstallResult(item, null, OperationOutcome.Succeeded, 0, "Instalado."))
            .ToList();
        return Task.FromResult(results);
    }
}

internal sealed class FakeUpdateService : IUpdateService
{
    public Func<CancellationToken, Task<IReadOnlyList<SoftwareUpdate>>>? CheckHandler { get; set; }

    public Func<CancellationToken, Task<ProcessResult>>? UpgradeAllHandler { get; set; }

    public Func<string, CancellationToken, Task<ProcessResult>>? UpgradePackageHandler { get; set; }

    public int CheckCalls { get; private set; }

    public int UpgradeAllCalls { get; private set; }

    public List<string> UpgradedPackages { get; } = [];

    public Task<IReadOnlyList<SoftwareUpdate>> CheckUpdatesAsync(CancellationToken cancellationToken = default)
    {
        CheckCalls++;
        return CheckHandler is null
            ? Task.FromResult<IReadOnlyList<SoftwareUpdate>>([])
            : CheckHandler(cancellationToken);
    }

    public Task<ProcessResult> UpgradeAllAsync(CancellationToken cancellationToken = default)
    {
        UpgradeAllCalls++;
        return UpgradeAllHandler is null
            ? Task.FromResult(new ProcessResult(0, "ok", string.Empty))
            : UpgradeAllHandler(cancellationToken);
    }

    public Task<ProcessResult> UpgradePackageAsync(string packageId, CancellationToken cancellationToken = default)
    {
        UpgradedPackages.Add(packageId);
        return UpgradePackageHandler is null
            ? Task.FromResult(new ProcessResult(0, "ok", string.Empty))
            : UpgradePackageHandler(packageId, cancellationToken);
    }
}

internal sealed class FakeDialogService : IDialogService
{
    public Func<InstallConfirmation, CancellationToken, Task<bool>> ConfirmHandler { get; set; } =
        static (_, _) => Task.FromResult(true);

    public Func<string, string, Task<bool>> ConfirmActionHandler { get; set; } =
        static (_, _) => Task.FromResult(true);

    public List<InstallConfirmation> Confirmations { get; } = [];

    public List<(string Title, string Message)> Actions { get; } = [];

    public List<(string Title, string Message)> Infos { get; } = [];

    public List<(string Title, string Message)> Errors { get; } = [];

    public Task<bool> ConfirmAsync(
        InstallConfirmation confirmation,
        CancellationToken cancellationToken = default)
    {
        Confirmations.Add(confirmation);
        return ConfirmHandler(confirmation, cancellationToken);
    }

    public Task<bool> ConfirmActionAsync(string title, string message)
    {
        Actions.Add((title, message));
        return ConfirmActionHandler(title, message);
    }

    public Task ShowInfoAsync(string title, string message)
    {
        Infos.Add((title, message));
        return Task.CompletedTask;
    }

    public Task ShowErrorAsync(string title, string message)
    {
        Errors.Add((title, message));
        return Task.CompletedTask;
    }
}

internal sealed class FakeSystemEnvironment : ISystemEnvironment
{
    public bool IsWindows { get; set; } = true;

    public bool IsAdministrator { get; set; }

    public string TemporaryDirectory => Path.GetTempPath();

    public List<string> OpenedUrls { get; } = [];

    public Exception? OpenUrlException { get; set; }

    public string? FindExecutable(string fileName) => null;

    public void OpenUrl(string url)
    {
        if (OpenUrlException is not null)
        {
            throw OpenUrlException;
        }

        OpenedUrls.Add(url);
    }
}

internal sealed class FakeElevationService : IElevationService
{
    public bool IsElevated { get; set; }

    public bool RestartResult { get; set; } = true;

    public int RestartCalls { get; private set; }

    public Task<bool> RestartElevatedAsync()
    {
        RestartCalls++;
        return Task.FromResult(RestartResult);
    }
}

internal sealed class FakeAppHost : IAppHost
{
    public int ShutdownCalls { get; private set; }

    public void Shutdown() => ShutdownCalls++;
}

internal sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "techkit-vm-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
        catch (IOException)
        {
            // Limpeza best-effort.
        }
    }
}

internal static class TestCatalog
{
    public static CatalogData Create()
    {
        var withWinget = new CatalogItem
        {
            Id = "alpha",
            Name = "Alpha App",
            Homepage = "https://example.com/alpha",
            Winget = "Alpha.App",
            Choco = "alpha",
            Notes = "editor de texto",
            Tags = ["produtividade"],
        };
        var withChocoOnly = new CatalogItem
        {
            Id = "beta",
            Name = "Beta Tool",
            Homepage = "https://example.com/beta",
            Choco = "beta",
        };
        var siteOnly = new CatalogItem
        {
            Id = "gama",
            Name = "Gama Site",
            Homepage = "https://example.com/gama",
            RequiresAdmin = true,
        };

        var categories = new[]
        {
            new CatalogCategory { Id = "cat-util", Name = "Utilitários", Items = [withWinget, withChocoOnly] },
            new CatalogCategory { Id = "cat-net", Name = "Internet", Items = [siteOnly] },
        };
        var kits = new[]
        {
            new KitDefinition { Id = "kit-basico", Name = "Kit Básico", Description = "Perfil base", Items = ["alpha", "beta", "inexistente"] },
        };
        var retired = new[]
        {
            new RetiredSoftware
            {
                Id = "old",
                Name = "Old App",
                Since = "2025-01-01",
                Reason = "Descontinuado.",
                ReplacedBy = ["alpha"],
            },
        };

        return new CatalogData(categories, kits, retired);
    }

    public static MainViewModel CreateViewModel(
        out FakeInstallationService installation,
        out FakeUpdateService updates,
        out FakeDialogService dialogs,
        out FakeSystemEnvironment environment,
        CatalogData? catalog = null,
        string? logPath = null,
        FakeElevationService? elevation = null,
        FakeAppHost? appHost = null,
        bool isAdministrator = false,
        Action<Action>? dispatch = null)
    {
        installation = new FakeInstallationService();
        updates = new FakeUpdateService();
        dialogs = new FakeDialogService();
        environment = new FakeSystemEnvironment { IsAdministrator = isAdministrator };
        return new MainViewModel(
            catalog ?? Create(),
            "catalog",
            installation,
            updates,
            environment,
            dialogs,
            logPath ?? Path.Combine(Path.GetTempPath(), "techkit-missing-" + Guid.NewGuid().ToString("N") + ".jsonl"),
            elevation,
            appHost ?? new FakeAppHost(),
            log: null,
            dispatch: dispatch);
    }
}
