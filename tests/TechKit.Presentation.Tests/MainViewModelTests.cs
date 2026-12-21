using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Updates;
using TechKit.Presentation.Services;
using TechKit.Presentation.ViewModels;

namespace TechKit.Presentation.Tests;

public sealed class MainViewModelTests
{
    [Fact]
    public void LoadsCatalogFiltersAndSummaries()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out _);

        Assert.Equal(3, viewModel.Categories.Count);
        Assert.Equal("Todas as categorias", viewModel.Categories[0].Name);
        Assert.Equal(3, viewModel.FilteredItems.Count);
        Assert.Contains("3 itens em 2 categorias", viewModel.CatalogSummary, StringComparison.Ordinal);
        Assert.Contains("1 kits", viewModel.CatalogSummary, StringComparison.Ordinal);
        Assert.Contains("Old App", viewModel.RetiredSummary, StringComparison.Ordinal);

        var kit = Assert.Single(viewModel.Kits);
        Assert.Equal("kit-basico", kit.Id);
        Assert.Equal(2, kit.Items.Count);
        Assert.Equal(["inexistente"], kit.MissingItemIds);
        Assert.True(kit.HasMissingItems);
        Assert.Contains("inexistente", kit.MissingItemsDisplay, StringComparison.Ordinal);
        Assert.Contains("Alpha App", kit.ItemsDisplay, StringComparison.Ordinal);
        Assert.Contains("Beta Tool", kit.ItemsDisplay, StringComparison.Ordinal);

        viewModel.SelectedCategory = viewModel.Categories.Single(static c => c.Id == "cat-net");
        var onlySite = Assert.Single(viewModel.FilteredItems);
        Assert.Equal("gama", onlySite.Id);

        viewModel.SelectedCategory = viewModel.Categories[0];
        viewModel.SearchText = "produtividade";
        Assert.Equal("alpha", Assert.Single(viewModel.FilteredItems).Id);

        viewModel.SearchText = "choco: beta";
        Assert.Equal("beta", Assert.Single(viewModel.FilteredItems).Id);

        viewModel.SearchText = "não-existe";
        Assert.Empty(viewModel.FilteredItems);
        Assert.Contains("0 de 3", viewModel.VisibleSummary, StringComparison.Ordinal);
    }

    [Fact]
    public void SelectionCommandsUpdateCountsAndRespectFilter()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out _);

        Assert.False(viewModel.ClearSelectionCommand.CanExecute(null));
        Assert.False(viewModel.InstallSelectedCommand.CanExecute(null));

        viewModel.SelectedCategory = viewModel.Categories.Single(static c => c.Id == "cat-util");
        viewModel.SelectAllVisibleCommand.Execute(null);

        Assert.Equal(2, viewModel.SelectedCount);
        Assert.Contains("2 de 3", viewModel.SelectedSummary, StringComparison.Ordinal);
        Assert.True(viewModel.InstallSelectedCommand.CanExecute(null));
        Assert.True(viewModel.ClearSelectionCommand.CanExecute(null));

        viewModel.FilteredItems[0].IsSelected = false;
        Assert.Equal(1, viewModel.SelectedCount);

        viewModel.ClearSelectionCommand.Execute(null);
        Assert.Equal(0, viewModel.SelectedCount);
        Assert.False(viewModel.InstallSelectedCommand.CanExecute(null));
        Assert.All(viewModel.FilteredItems, static item => Assert.False(item.IsSelected));
    }

    [Fact]
    public async Task InstallSelectedInvokesServiceWiresConfirmationAndUpdatesProgress()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        var confirmInvoked = false;
        dialogs.ConfirmHandler = (_, _) =>
        {
            confirmInvoked = true;
            return Task.FromResult(true);
        };
        installation.ItemsHandler = (items, options, cancellationToken) =>
        {
            _ = cancellationToken;
            options.Progress!.Report(new InstallProgress(items[0].Id, InstallPhase.Running, "Executando alpha..."));
            var confirmation = new InstallConfirmation(
                PackageManagerKind.DirectDownload,
                items[0],
                "https://example.com/alpha.exe",
                null);
            var confirmed = options.ConfirmAsync!(confirmation, cancellationToken).GetAwaiter().GetResult();
            Assert.True(confirmed);
            IReadOnlyList<InstallResult> results = items
                .Select(item => new InstallResult(item, null, OperationOutcome.Succeeded, 0, "Instalado com sucesso."))
                .ToList();
            return Task.FromResult(results);
        };

        viewModel.FilteredItems[0].IsSelected = true;
        viewModel.FilteredItems[1].IsSelected = true;

        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.Equal(2, installation.LastItems.Count);
        Assert.False(installation.LastOptions!.DryRun);
        Assert.NotNull(installation.LastOptions.Progress);
        Assert.NotNull(installation.LastOptions.ConfirmAsync);
        Assert.True(confirmInvoked);
        var confirmation = Assert.Single(dialogs.Confirmations);
        Assert.Equal("alpha", confirmation.Item.Id);
        Assert.Equal("Instalado", viewModel.FilteredItems[0].Status);
        Assert.Equal("Instalado", viewModel.FilteredItems[1].Status);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Execução");
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Instalado");
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Resumo");
        Assert.Contains("2 concluído(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);
        Assert.False(viewModel.IsBusy);
        Assert.Equal(string.Empty, viewModel.ProgressText);
    }

    [Fact]
    public async Task InstallSelectedHandlesUnconfirmedDownloadAsCancelled()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        dialogs.ConfirmHandler = static (_, _) => Task.FromResult(false);
        installation.ItemsHandler = (items, options, cancellationToken) =>
        {
            var confirmation = new InstallConfirmation(
                PackageManagerKind.DirectDownload,
                items[0],
                "https://example.com/alpha.exe",
                null);
            var confirmed = options.ConfirmAsync!(confirmation, cancellationToken).GetAwaiter().GetResult();
            IReadOnlyList<InstallResult> results = confirmed
                ? [new InstallResult(items[0], null, OperationOutcome.Succeeded, 0, "Instalado.")]
                : [new InstallResult(items[0], null, OperationOutcome.Cancelled, null, "Download não confirmado pelo usuário.")];
            return Task.FromResult(results);
        };

        viewModel.FilteredItems[0].IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.Single(dialogs.Confirmations);
        Assert.Equal("Cancelado", viewModel.FilteredItems[0].Status);
        Assert.Contains("1 cancelado(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Cancelado");
    }

    [Fact]
    public async Task DryRunPassesOptionAndMarksSimulated()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        installation.ItemsHandler = (items, _, _) =>
        {
            IReadOnlyList<InstallResult> results =
            [
                new InstallResult(items[0], null, OperationOutcome.Skipped, null, "Simulação: abrir site oficial"),
            ];
            return Task.FromResult(results);
        };

        viewModel.IsDryRun = true;
        viewModel.FilteredItems[0].IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.True(installation.LastOptions!.DryRun);
        Assert.Equal("Simulado", viewModel.FilteredItems[0].Status);
        Assert.Contains("1 simulado(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);
    }

    [Fact]
    public async Task InstallFailureShowsErrorDialogAndMarksItem()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        installation.ItemsHandler = (items, _, _) =>
        {
            IReadOnlyList<InstallResult> results =
            [
                new InstallResult(items[0], null, OperationOutcome.Failed, 1, "Falha simulada."),
            ];
            return Task.FromResult(results);
        };

        viewModel.FilteredItems[0].IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.Equal("Falha", viewModel.FilteredItems[0].Status);
        Assert.Contains("1 com falha(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        var error = Assert.Single(dialogs.Errors);
        Assert.Contains("Alpha App", error.Message, StringComparison.Ordinal);
        Assert.Contains("Falha simulada.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnexpectedInstallExceptionIsReportedWithoutCrashing()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        installation.ItemsHandler = (_, _, _) => throw new InvalidOperationException("erro inesperado");

        viewModel.FilteredItems[0].IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.False(viewModel.IsBusy);
        Assert.Contains("erro inesperado", viewModel.StatusMessage, StringComparison.Ordinal);
        var error = Assert.Single(dialogs.Errors);
        Assert.Contains("erro inesperado", error.Message, StringComparison.Ordinal);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Erro");
    }

    [Fact]
    public async Task InstallKitPassesDefinitionAndReportsAllResults()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        installation.KitHandler = (kit, options, _) =>
        {
            options.Progress!.Report(new InstallProgress(kit.Items[0], InstallPhase.Running, "Executando alpha..."));
            var alpha = new CatalogItem { Id = "alpha", Name = "Alpha App", Homepage = "https://example.com/alpha" };
            var beta = new CatalogItem { Id = "beta", Name = "Beta Tool", Homepage = "https://example.com/beta" };
            IReadOnlyList<InstallResult> results =
            [
                new InstallResult(alpha, null, OperationOutcome.Succeeded, 0, "Instalado."),
                new InstallResult(beta, null, OperationOutcome.Succeeded, 0, "Instalado."),
            ];
            return Task.FromResult(new KitInstallResult(kit.Id, results));
        };

        var kit = Assert.Single(viewModel.Kits);
        await viewModel.InstallKitCommand.ExecuteAsync(kit);

        Assert.Equal("kit-basico", installation.LastKit!.Id);
        Assert.Contains("Kit Kit Básico: 2 concluído(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Contains("1 não executado(s) de 3", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task InstallKitReportsMissingItemFailureFromService()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        installation.KitHandler = (kit, _, _) =>
        {
            var alpha = new CatalogItem { Id = "alpha", Name = "Alpha App", Homepage = "https://example.com/alpha" };
            var beta = new CatalogItem { Id = "beta", Name = "Beta Tool", Homepage = "https://example.com/beta" };
            var missing = new CatalogItem { Id = "inexistente", Name = "inexistente", Homepage = string.Empty };
            IReadOnlyList<InstallResult> results =
            [
                new InstallResult(alpha, null, OperationOutcome.Succeeded, 0, "Instalado."),
                new InstallResult(beta, null, OperationOutcome.Succeeded, 0, "Instalado."),
                new InstallResult(missing, null, OperationOutcome.Failed, null, "Item do kit não encontrado no catálogo: 'inexistente'."),
            ];
            return Task.FromResult(new KitInstallResult(kit.Id, results));
        };

        var kit = Assert.Single(viewModel.Kits);
        await viewModel.InstallKitCommand.ExecuteAsync(kit);

        Assert.Contains("2 concluído(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Contains("1 com falha(s)", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Contains("de 3", viewModel.StatusMessage, StringComparison.Ordinal);
        var error = Assert.Single(dialogs.Errors);
        Assert.Contains("inexistente", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AdminItemsWarnBeforeInstallingWhenNotElevated()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);
        var gama = viewModel.FilteredItems.Single(static item => item.Id == "gama");
        Assert.True(gama.RequiresAdmin);
        Assert.Equal("Admin", gama.AdminLabel);

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(false);
        gama.IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.Empty(installation.LastItems);
        var action = Assert.Single(dialogs.Actions);
        Assert.Contains("Gama Site", action.Message, StringComparison.Ordinal);
        Assert.Contains("administrador", action.Message, StringComparison.Ordinal);
        Assert.Contains("exigem administrador", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Cancelado");
        Assert.False(viewModel.IsBusy);

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(true);
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);
        Assert.Single(installation.LastItems);
        Assert.Equal("gama", installation.LastItems[0].Id);
    }

    [Fact]
    public async Task AdminItemsDoNotWarnWhenElevated()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _,
            isAdministrator: true);
        var gama = viewModel.FilteredItems.Single(static item => item.Id == "gama");
        gama.IsSelected = true;

        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        Assert.Empty(dialogs.Actions);
        Assert.Single(installation.LastItems);
    }

    [Fact]
    public async Task CancelStopsRunningInstallationAndResetsBusyState()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out var dialogs,
            out _);

        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelled = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        installation.ItemsHandler = async (_, _, cancellationToken) =>
        {
            started.TrySetResult();
            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                cancelled.TrySetResult();
                throw;
            }

            return [];
        };

        viewModel.FilteredItems[0].IsSelected = true;
        var runTask = viewModel.InstallSelectedCommand.ExecuteAsync(null);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.True(viewModel.IsBusy);
        Assert.False(viewModel.InstallSelectedCommand.CanExecute(null));
        Assert.False(viewModel.CheckUpdatesCommand.CanExecute(null));
        Assert.True(viewModel.CancelCommand.CanExecute(null));

        viewModel.CancelCommand.Execute(null);
        await cancelled.Task.WaitAsync(TimeSpan.FromSeconds(5));
        await runTask.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.False(viewModel.IsBusy);
        Assert.False(viewModel.CancelCommand.CanExecute(null));
        Assert.True(viewModel.InstallSelectedCommand.CanExecute(null));
        Assert.Equal("Operação cancelada.", viewModel.StatusMessage);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Cancelado");
        Assert.Empty(dialogs.Errors);
    }

    [Fact]
    public async Task InitializeAndRefreshLoadPersistedLogNewestFirst()
    {
        using var temp = new TempDirectory();
        var logPath = Path.Combine(temp.Path, "logs", "operations.jsonl");

        using (var log = new JsonLinesOperationLog(logPath))
        {
            log.Record(new OperationLogEntry(
                DateTimeOffset.UnixEpoch, "install", "alpha", OperationOutcome.Succeeded, 0,
                TimeSpan.FromSeconds(1.5), "ok"));
            log.Record(new OperationLogEntry(
                DateTimeOffset.UnixEpoch.AddMinutes(1), "install", "beta", OperationOutcome.Failed, 1,
                TimeSpan.FromSeconds(2), "falhou"));
        }

        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out _, logPath: logPath);

        await viewModel.InitializeAsync();

        Assert.Equal(2, viewModel.Logs.Count);
        Assert.Equal("beta", viewModel.Logs[0].Target);
        Assert.Equal("Falha", viewModel.Logs[0].Outcome);
        Assert.Equal("alpha", viewModel.Logs[1].Target);
        Assert.Equal("Sucesso", viewModel.Logs[1].Outcome);
        Assert.Equal("1.50 s", viewModel.Logs[1].Duration);

        using (var log = new JsonLinesOperationLog(logPath))
        {
            log.Record(new OperationLogEntry(
                DateTimeOffset.UnixEpoch.AddMinutes(2), "upgrade", "winget", OperationOutcome.Skipped, null,
                TimeSpan.Zero, "simulado"));
        }

        await viewModel.RefreshLogsCommand.ExecuteAsync(null);

        Assert.Equal(3, viewModel.Logs.Count);
        Assert.Equal("winget", viewModel.Logs[0].Target);
        Assert.Equal("Simulado", viewModel.Logs[0].Outcome);
        Assert.Contains("3 registro(s)", viewModel.StatusMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RefreshLogsWithNoFileShowsEmptyStatus()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out _, out _, out _);

        await viewModel.RefreshLogsCommand.ExecuteAsync(null);

        Assert.Empty(viewModel.Logs);
        Assert.Contains("Nenhum registro", viewModel.StatusMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CheckUpdatesPopulatesList()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out var updates, out var dialogs, out _);
        updates.CheckHandler = _ => Task.FromResult<IReadOnlyList<SoftwareUpdate>>(
        [
            new SoftwareUpdate("Firefox", "Mozilla.Firefox", "120.0", "121.0", "winget"),
            new SoftwareUpdate("Git", "Git.Git", "2.40.0", "2.41.0", "winget"),
        ]);

        await viewModel.CheckUpdatesCommand.ExecuteAsync(null);

        Assert.Equal(1, updates.CheckCalls);
        Assert.Equal(2, viewModel.Updates.Count);
        Assert.Equal("2 atualização(ões) disponível(is).", viewModel.UpdatesSummary);
        Assert.Equal(viewModel.UpdatesSummary, viewModel.StatusMessage);
        Assert.Contains(viewModel.Activities, static entry => entry.Target == "winget" && entry.Phase == "Atualizações");
        Assert.Empty(dialogs.Infos);
        Assert.Empty(dialogs.Errors);
    }

    [Fact]
    public async Task CheckUpdatesUnavailableShowsInfoAndClearsList()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out var updates, out var dialogs, out _);
        updates.CheckHandler = _ => throw new InvalidOperationException("winget não está disponível nesta máquina.");

        await viewModel.CheckUpdatesCommand.ExecuteAsync(null);

        Assert.Empty(viewModel.Updates);
        Assert.Equal("winget não está disponível nesta máquina.", viewModel.UpdatesSummary);
        Assert.Equal(viewModel.UpdatesSummary, viewModel.StatusMessage);
        var info = Assert.Single(dialogs.Infos);
        Assert.Contains("winget não está disponível", info.Message, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public async Task UpgradePackageConfirmsUpdatesRemovesFromListAndReportsFailure()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out var updates, out var dialogs, out _);
        updates.CheckHandler = _ => Task.FromResult<IReadOnlyList<SoftwareUpdate>>(
        [
            new SoftwareUpdate("Firefox", "Mozilla.Firefox", "120.0", "121.0", "winget"),
            new SoftwareUpdate("Git", "Git.Git", "2.40.0", "2.41.0", "winget"),
        ]);
        await viewModel.CheckUpdatesCommand.ExecuteAsync(null);

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(false);
        await viewModel.UpgradePackageCommand.ExecuteAsync(viewModel.Updates[0]);
        Assert.Empty(updates.UpgradedPackages);
        var action = Assert.Single(dialogs.Actions);
        Assert.Contains("Mozilla.Firefox", action.Message, StringComparison.Ordinal);

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(true);
        await viewModel.UpgradePackageCommand.ExecuteAsync(viewModel.Updates[0]);
        Assert.Equal(["Mozilla.Firefox"], updates.UpgradedPackages);
        var remaining = Assert.Single(viewModel.Updates);
        Assert.Equal("Git.Git", remaining.PackageId);
        Assert.Contains("atualizado para 121.0", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);

        updates.UpgradePackageHandler = static (_, _) => Task.FromResult(new ProcessResult(1, string.Empty, "erro no winget"));
        var gitUpdate = viewModel.Updates[0];
        await viewModel.UpgradePackageCommand.ExecuteAsync(gitUpdate);
        Assert.Equal("erro no winget", viewModel.StatusMessage.Replace("Falha: ", string.Empty, StringComparison.Ordinal));
        var error = Assert.Single(dialogs.Errors);
        Assert.Equal("erro no winget", error.Message);
        Assert.Single(viewModel.Updates);
    }

    [Fact]
    public async Task UpgradeAllRespectsConfirmationAndHandlesSuccessAndFailure()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out var updates, out var dialogs, out _);
        updates.CheckHandler = _ => Task.FromResult<IReadOnlyList<SoftwareUpdate>>(
        [
            new SoftwareUpdate("Firefox", "Mozilla.Firefox", "120.0", "121.0", "winget"),
        ]);
        await viewModel.CheckUpdatesCommand.ExecuteAsync(null);

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(false);
        await viewModel.UpgradeAllCommand.ExecuteAsync(null);
        Assert.Equal(0, updates.UpgradeAllCalls);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Cancelado");

        dialogs.ConfirmActionHandler = static (_, _) => Task.FromResult(true);
        await viewModel.UpgradeAllCommand.ExecuteAsync(null);
        Assert.Equal(1, updates.UpgradeAllCalls);
        Assert.Empty(viewModel.Updates);
        Assert.Contains("Atualizações aplicadas", viewModel.UpdatesSummary, StringComparison.Ordinal);
        Assert.Contains("atualizados via winget", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);

        updates.UpgradeAllHandler = static _ => Task.FromResult(new ProcessResult(2, string.Empty, "falha geral"));
        await viewModel.UpgradeAllCommand.ExecuteAsync(null);
        Assert.Equal(2, updates.UpgradeAllCalls);
        var error = Assert.Single(dialogs.Errors);
        Assert.Equal("falha geral", error.Message);
        Assert.Contains("falha geral", viewModel.StatusMessage, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RestartElevatedCallsServiceAndShutsDown()
    {
        var elevation = new FakeElevationService { IsElevated = false, RestartResult = true };
        var host = new FakeAppHost();
        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out var environment, elevation: elevation, appHost: host);

        Assert.False(viewModel.IsElevated);
        Assert.Equal("Usuário padrão", viewModel.PrivilegeLabel);
        Assert.True(viewModel.RestartElevatedCommand.CanExecute(null));

        await viewModel.RestartElevatedCommand.ExecuteAsync(null);

        Assert.Equal(1, elevation.RestartCalls);
        Assert.Equal(1, host.ShutdownCalls);
        Assert.True(environment.IsWindows);
    }

    [Fact]
    public async Task RestartElevatedHandlesDeniedAndAdminState()
    {
        var elevation = new FakeElevationService { IsElevated = false, RestartResult = false };
        var host = new FakeAppHost();
        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out _, elevation: elevation, appHost: host);

        await viewModel.RestartElevatedCommand.ExecuteAsync(null);
        Assert.Equal(0, host.ShutdownCalls);
        Assert.Contains("Não foi possível reiniciar", viewModel.StatusMessage, StringComparison.Ordinal);

        var admin = TestCatalog.CreateViewModel(
            out _, out _, out _, out _,
            elevation: new FakeElevationService { IsElevated = true },
            isAdministrator: true);

        Assert.True(admin.IsElevated);
        Assert.Equal("Administrador", admin.PrivilegeLabel);
        Assert.False(admin.RestartElevatedCommand.CanExecute(null));
    }

    [Fact]
    public async Task OpenHomepageUsesEnvironmentAndReportsErrors()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out _, out var dialogs, out var environment);
        var item = viewModel.FilteredItems[0];

        await viewModel.OpenHomepageCommand.ExecuteAsync(item);

        Assert.Equal(item.Homepage, Assert.Single(environment.OpenedUrls));
        var confirmation = Assert.Single(dialogs.Confirmations);
        Assert.Equal(PackageManagerKind.OfficialSite, confirmation.Kind);
        Assert.Equal(item.Homepage, confirmation.Url);
        Assert.Contains("aberto no navegador", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Empty(dialogs.Errors);

        environment.OpenUrlException = new InvalidOperationException("somente https");
        await viewModel.OpenHomepageCommand.ExecuteAsync(item);

        var error = Assert.Single(dialogs.Errors);
        Assert.Equal("somente https", error.Message);
    }

    [Fact]
    public async Task OpenHomepageDoesNotOpenWhenConfirmationDenied()
    {
        var viewModel = TestCatalog.CreateViewModel(out _, out _, out var dialogs, out var environment);
        dialogs.ConfirmHandler = static (_, _) => Task.FromResult(false);
        var item = viewModel.FilteredItems[0];

        await viewModel.OpenHomepageCommand.ExecuteAsync(item);

        Assert.Empty(environment.OpenedUrls);
        Assert.Contains("cancelada", viewModel.StatusMessage, StringComparison.Ordinal);
        Assert.Single(dialogs.Confirmations);
        Assert.Empty(dialogs.Errors);
    }

    [Fact]
    public async Task NullCommandParametersAreIgnored()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation, out var updates, out var dialogs, out var environment);

        await viewModel.InstallKitCommand.ExecuteAsync(null);
        await viewModel.UpgradePackageCommand.ExecuteAsync(null);
        await viewModel.OpenHomepageCommand.ExecuteAsync(null);

        Assert.Empty(installation.LastItems);
        Assert.Empty(updates.UpgradedPackages);
        Assert.Empty(environment.OpenedUrls);
        Assert.Empty(dialogs.Confirmations);
        Assert.Empty(dialogs.Errors);
    }

    [Fact]
    public async Task InitializeWithDirectoryPathDoesNotThrow()
    {
        using var temp = new TempDirectory();
        var viewModel = TestCatalog.CreateViewModel(
            out _, out _, out _, out _, logPath: temp.Path);

        await viewModel.InitializeAsync();

        Assert.Empty(viewModel.Logs);
    }

    [Fact]
    public async Task DispatchMarshalsCollectionMutationsAndProgress()
    {
        var queued = new Queue<Action>();
        var dispatchCalls = 0;
        var viewModel = TestCatalog.CreateViewModel(
            out var installation,
            out _,
            out _,
            out _,
            dispatch: action =>
            {
                dispatchCalls++;
                queued.Enqueue(action);
            });

        // A carga inicial do catálogo passa pelo dispatcher.
        Assert.Empty(viewModel.FilteredItems);
        Assert.True(dispatchCalls > 0);
        Drain(queued);
        Assert.Equal(3, viewModel.FilteredItems.Count);

        installation.ItemsHandler = (items, options, _) =>
        {
            options.Progress!.Report(new InstallProgress(items[0].Id, InstallPhase.Running, "Executando alpha..."));
            IReadOnlyList<InstallResult> results =
            [
                new InstallResult(items[0], null, OperationOutcome.Succeeded, 0, "Instalado."),
            ];
            return Task.FromResult(results);
        };

        viewModel.FilteredItems[0].IsSelected = true;
        await viewModel.InstallSelectedCommand.ExecuteAsync(null);

        // Sem drenar o dispatcher, o progresso ainda não tocou a UI.
        Assert.Equal("Pronto", viewModel.FilteredItems[0].Status);
        Drain(queued);
        Assert.Equal("Instalado", viewModel.FilteredItems[0].Status);
        Assert.NotEmpty(viewModel.Activities);
        Assert.Contains(viewModel.Activities, static entry => entry.Phase == "Execução");
    }

    private static void Drain(Queue<Action> queued)
    {
        while (queued.Count > 0)
        {
            queued.Dequeue()();
        }
    }

    [Fact]
    public async Task CommandsIgnoreCallsWhileBusy()
    {
        var viewModel = TestCatalog.CreateViewModel(
            out var installation, out var updates, out _, out _);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        installation.ItemsHandler = async (_, _, cancellationToken) =>
        {
            started.TrySetResult();
            await release.Task.WaitAsync(cancellationToken);
            return [new InstallResult(TestCatalog.Create().GetItem("alpha"), null, OperationOutcome.Succeeded, 0, "ok")];
        };

        viewModel.FilteredItems[0].IsSelected = true;
        var runTask = viewModel.InstallSelectedCommand.ExecuteAsync(null);
        await started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        await viewModel.CheckUpdatesCommand.ExecuteAsync(null);
        Assert.Equal(0, updates.CheckCalls);
        Assert.False(viewModel.CheckUpdatesCommand.CanExecute(null));

        release.TrySetResult();
        await runTask.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.False(viewModel.IsBusy);
    }

    [Fact]
    public void LogEntryAndItemViewModelsFormatAndMatch()
    {
        var entry = new OperationLogEntry(
            DateTimeOffset.UnixEpoch, "install", "alpha", OperationOutcome.Cancelled, null,
            TimeSpan.FromSeconds(0.25), "cancelado");
        var row = LogEntryViewModel.FromEntry(entry);

        Assert.Equal("install", row.Operation);
        Assert.Equal("Cancelado", row.Outcome);
        Assert.Equal("-", row.ExitCode);
        Assert.Equal("0.25 s", row.Duration);

        var catalog = TestCatalog.Create();
        var alpha = new CatalogItemViewModel(catalog.GetItem("alpha"), "cat-util", "Utilitários");
        Assert.Contains("winget: Alpha.App", alpha.PackagesSummary, StringComparison.Ordinal);
        Assert.Contains("choco: alpha", alpha.PackagesSummary, StringComparison.Ordinal);
        Assert.True(alpha.Matches("PRODUTIVIDADE"));
        Assert.True(alpha.Matches("editor de texto"));
        Assert.False(alpha.RequiresAdmin);
        Assert.Equal(string.Empty, alpha.AdminLabel);

        var gama = new CatalogItemViewModel(catalog.GetItem("gama"), "cat-net", "Internet");
        Assert.Equal("site oficial", gama.PackagesSummary);
        Assert.True(gama.RequiresAdmin);
        Assert.Equal("Admin", gama.AdminLabel);
    }
}
