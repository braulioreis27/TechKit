using System.Windows;
using TechKit.Core.Installation;
using TechKit.Core.Packages;
using TechKit.Presentation.Services;

namespace TechKit.App.Services;

/// <summary>Diálogos modais WPF: confirmações de download/site, atualizações e mensagens.</summary>
public sealed class WpfDialogService : IDialogService
{
    public Task<bool> ConfirmAsync(
        InstallConfirmation confirmation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(confirmation);
        cancellationToken.ThrowIfCancellationRequested();

        var (title, message) = confirmation.Kind switch
        {
            PackageManagerKind.DirectDownload => ("Confirmar download", BuildDownloadMessage(confirmation)),
            PackageManagerKind.OfficialSite => ("Abrir site oficial", BuildSiteMessage(confirmation)),
            _ => ("Confirmar operação", $"Confirmar operação para {confirmation.Item.Name} ({confirmation.Item.Id})?"),
        };

        return ConfirmOnUiAsync(title, message);
    }

    public Task<bool> ConfirmActionAsync(string title, string message) =>
        ConfirmOnUiAsync(title, message);

    public Task ShowInfoAsync(string title, string message) =>
        InvokeOnUi(() => ShowMessageBox(title, message, MessageBoxButton.OK, MessageBoxImage.Information));

    public Task ShowErrorAsync(string title, string message) =>
        InvokeOnUi(() => ShowMessageBox(title, message, MessageBoxButton.OK, MessageBoxImage.Error));

    private static Task<bool> ConfirmOnUiAsync(string title, string message) =>
        InvokeOnUi(() => ShowMessageBox(title, message, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes);

    private static Task<T> InvokeOnUi<T>(Func<T> action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.CheckAccess())
        {
            return Task.FromResult(action());
        }

        return dispatcher.InvokeAsync(action).Task;
    }

    private static Task InvokeOnUi(Action action)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher is null || dispatcher.CheckAccess())
        {
            action();
            return Task.CompletedTask;
        }

        return dispatcher.InvokeAsync(action).Task;
    }

    private static MessageBoxResult ShowMessageBox(
        string title,
        string message,
        MessageBoxButton buttons,
        MessageBoxImage image)
    {
        var owner = Application.Current?.MainWindow;
        return owner is not null && owner.IsVisible
            ? MessageBox.Show(owner, message, title, buttons, image)
            : MessageBox.Show(message, title, buttons, image);
    }

    private static string BuildDownloadMessage(InstallConfirmation confirmation)
    {
        var hash = string.IsNullOrWhiteSpace(confirmation.Sha256)
            ? "(não informado; será exigida assinatura Authenticode válida)"
            : confirmation.Sha256;

        return "O TechKit precisa baixar e executar um instalador:\n\n" +
               $"Software: {confirmation.Item.Name} ({confirmation.Item.Id})\n" +
               $"URL: {confirmation.Url}\n" +
               $"SHA-256: {hash}\n\n" +
               "O arquivo será verificado antes da execução. Continuar?";
    }

    private static string BuildSiteMessage(InstallConfirmation confirmation) =>
        $"Abrir o site oficial de {confirmation.Item.Name}?\n\n{confirmation.Url}";
}
