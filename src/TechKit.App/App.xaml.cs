using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TechKit.App.Services;
using TechKit.Core;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Downloads;
using TechKit.Core.Installation;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Security;
using TechKit.Core.Updates;
using TechKit.Presentation.Services;
using TechKit.Presentation.ViewModels;

namespace TechKit.App;

/// <summary>Aplicação WPF do TechKit: composição de serviços (DI) e inicialização da janela.</summary>
public partial class App : Application
{
    private ServiceProvider? _services;

    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "Falhas de inicialização (catálogo ausente/corrompido etc.) são exibidas ao usuário.")]
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        try
        {
            _services = BuildServices();
            var window = _services.GetRequiredService<MainWindow>();
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Não foi possível iniciar o TechKit:\n\n{ex.Message}",
                "TechKit",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _services?.Dispose();
        base.OnExit(e);
    }

    private static ServiceProvider BuildServices()
    {
        var catalogDirectory = CatalogLocator.FindCatalogDirectory();
        var catalog = new CatalogLoader().LoadFromDirectory(catalogDirectory);

        var services = new ServiceCollection();
        services.AddSingleton(catalog);
        services.AddSingleton(catalogDirectory);

        services.AddSingleton<ISystemEnvironment, SystemEnvironment>();
        services.AddSingleton<IProcessRunner, ProcessRunner>();
        services.AddSingleton(_ => SafeDownloader.CreateHttpClient());
        services.AddSingleton<SafeDownloader>();
        services.AddSingleton<ISignatureVerifier>(sp => new PowerShellSignatureVerifier(
            sp.GetRequiredService<IProcessRunner>(),
            sp.GetRequiredService<ISystemEnvironment>()));
        services.AddSingleton<IOperationLog>(_ => CreateOperationLog());
        services.AddSingleton<InstallStrategyResolver>();
        services.AddSingleton<IInstallationService, InstallationService>();
        services.AddSingleton<IUpdateService, WingetUpdateService>();

        services.AddSingleton<IDialogService, WpfDialogService>();
        services.AddSingleton<IElevationService, WindowsElevationService>();
        services.AddSingleton<IAppHost, WpfAppHost>();

        services.AddSingleton(sp => new MainViewModel(
            sp.GetRequiredService<CatalogData>(),
            sp.GetRequiredService<string>(),
            sp.GetRequiredService<IInstallationService>(),
            sp.GetRequiredService<IUpdateService>(),
            sp.GetRequiredService<ISystemEnvironment>(),
            sp.GetRequiredService<IDialogService>(),
            AppPaths.OperationLogPath,
            sp.GetRequiredService<IElevationService>(),
            sp.GetRequiredService<IAppHost>(),
            sp.GetRequiredService<IOperationLog>(),
            DispatchToUi));

        services.AddSingleton<MainWindow>();
        return services.BuildServiceProvider();
    }

    private static IOperationLog CreateOperationLog()
    {
        try
        {
            return new JsonLinesOperationLog(AppPaths.OperationLogPath);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return new InMemoryOperationLog();
        }
    }

    private static void DispatchToUi(Action action)
    {
        var dispatcher = Current.Dispatcher;
        if (dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            dispatcher.Invoke(action);
        }
    }
}
