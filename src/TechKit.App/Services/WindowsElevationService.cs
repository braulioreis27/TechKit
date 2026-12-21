using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using TechKit.Core.Abstractions;
using TechKit.Presentation.Services;

namespace TechKit.App.Services;

/// <summary>Reinicia o TechKit com UAC (runas) quando o processo não está elevado.</summary>
public sealed class WindowsElevationService : IElevationService
{
    private readonly ISystemEnvironment _environment;

    public WindowsElevationService(ISystemEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);
        _environment = environment;
    }

    public bool IsElevated => _environment.IsAdministrator;

    public Task<bool> RestartElevatedAsync()
    {
        if (IsElevated || !_environment.IsWindows)
        {
            return Task.FromResult(false);
        }

        var executablePath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(executablePath))
        {
            return Task.FromResult(false);
        }

        try
        {
            var startInfo = new ProcessStartInfo(executablePath)
            {
                UseShellExecute = true,
                Verb = "runas",
            };
            using var process = Process.Start(startInfo);
            return Task.FromResult(process is not null);
        }
        catch (Win32Exception)
        {
            // UAC cancelado pelo usuário ou elevação indisponível.
            return Task.FromResult(false);
        }
        catch (InvalidOperationException)
        {
            return Task.FromResult(false);
        }
    }
}

/// <summary>Encerra a aplicação WPF atual (usado após reiniciar elevado).</summary>
public sealed class WpfAppHost : IAppHost
{
    public void Shutdown() => Application.Current?.Shutdown();
}
