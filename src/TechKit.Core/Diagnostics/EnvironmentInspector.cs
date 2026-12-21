using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;

namespace TechKit.Core.Diagnostics;

/// <summary>Resumo do ambiente onde o TechKit está rodando.</summary>
public sealed record EnvironmentReport(
    bool IsWindows,
    bool IsAdministrator,
    string? WingetPath,
    string? WingetVersion,
    string? ChocolateyPath,
    string? ChocolateyVersion,
    string? CatalogDirectory,
    int ActiveItems,
    int WingetItems,
    int ChocolateyItems);

/// <summary>Inspeciona sistema operacional, privilégios, gerenciadores e catálogo.</summary>
public sealed class EnvironmentInspector
{
    private readonly IProcessRunner _processRunner;
    private readonly ISystemEnvironment _environment;

    public EnvironmentInspector(IProcessRunner processRunner, ISystemEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(processRunner);
        ArgumentNullException.ThrowIfNull(environment);
        _processRunner = processRunner;
        _environment = environment;
    }

    public async Task<EnvironmentReport> InspectAsync(
        CatalogData catalog,
        string? catalogDirectory,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var wingetPath = _environment.FindExecutable("winget");
        var chocoPath = _environment.FindExecutable("choco");

        var wingetVersion = wingetPath is null
            ? null
            : await TryGetVersionAsync(wingetPath, cancellationToken).ConfigureAwait(false);
        var chocoVersion = chocoPath is null
            ? null
            : await TryGetVersionAsync(chocoPath, cancellationToken).ConfigureAwait(false);

        var items = catalog.AllItems;
        return new EnvironmentReport(
            IsWindows: _environment.IsWindows,
            IsAdministrator: _environment.IsAdministrator,
            WingetPath: wingetPath,
            WingetVersion: wingetVersion,
            ChocolateyPath: chocoPath,
            ChocolateyVersion: chocoVersion,
            CatalogDirectory: catalogDirectory,
            ActiveItems: items.Count,
            WingetItems: items.Count(static item => !string.IsNullOrWhiteSpace(item.Winget)),
            ChocolateyItems: items.Count(static item => !string.IsNullOrWhiteSpace(item.Choco)));
    }

    private async Task<string?> TryGetVersionAsync(string executablePath, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _processRunner
                .RunAsync(
                    new ProcessRequest(executablePath, ["--version"], TimeSpan.FromSeconds(20)),
                    cancellationToken)
                .ConfigureAwait(false);

            if (!result.Succeeded)
            {
                return null;
            }

            return result.StandardOutput
                .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .FirstOrDefault();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception)
        {
            return null;
        }
    }
}
