using CommunityToolkit.Mvvm.Input;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Packages;

namespace TechKit.Presentation.ViewModels;

public sealed partial class MainViewModel
{
    private bool CanInstallSelected() => !IsBusy && SelectedCount > 0;

    private bool CanInstallKit(KitViewModel? kit) => !IsBusy && kit is not null;

    private bool CanClearSelection() => !IsBusy && SelectedCount > 0;

    private bool CanRestartElevated() =>
        !IsBusy && !IsElevated && _environment.IsWindows && _elevationService is not null;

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
            if (!await ConfirmAdministrativeItemsAsync(selected, token))
            {
                return;
            }

            var options = CreateInstallOptions();
            var results = await _installationService.InstallItemsAsync(selected, options, token);
            await ApplyInstallResultsAsync(results, selected.Count, $"Instalação de {selected.Count} item(ns)");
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
            if (!await ConfirmAdministrativeItemsAsync(kit.Items, token))
            {
                return;
            }

            var options = CreateInstallOptions();
            var result = await _installationService.InstallKitAsync(kit.Definition, options, token);
            await ApplyInstallResultsAsync(result.Results, kit.Definition.Items.Count, $"Kit {kit.Name}");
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

    [RelayCommand]
    private async Task OpenHomepageAsync(CatalogItemViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var confirmation = new InstallConfirmation(
            PackageManagerKind.OfficialSite,
            item.Item,
            item.Homepage,
            null);
        var confirmed = await _dialogs.ConfirmAsync(confirmation, CancellationToken.None);
        if (!confirmed)
        {
            StatusMessage = $"Abertura do site de {item.Name} cancelada.";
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

    private async Task<bool> ConfirmAdministrativeItemsAsync(
        IReadOnlyList<CatalogItem> items,
        CancellationToken cancellationToken)
    {
        if (IsElevated)
        {
            return true;
        }

        var adminItems = items
            .Where(static item => item.RequiresAdmin)
            .Select(static item => item.Name)
            .ToList();
        if (adminItems.Count == 0)
        {
            return true;
        }

        cancellationToken.ThrowIfCancellationRequested();
        var names = string.Join('\n', adminItems.Select(static name => $"• {name}"));
        var confirmed = await _dialogs.ConfirmActionAsync(
            "Privilégios administrativos",
            "Os itens a seguir exigem administrador e falharão enquanto o TechKit não estiver elevado:\n\n" +
            $"{names}\n\n" +
            "Use o botão \"Executar como administrador\" para reiniciar o TechKit elevado. " +
            "Deseja continuar mesmo assim?");
        if (!confirmed)
        {
            StatusMessage = "Instalação cancelada: itens exigem administrador.";
            AddActivity("sistema", "Cancelado", "Instalação cancelada: itens exigem administrador.");
        }

        return confirmed;
    }
}
