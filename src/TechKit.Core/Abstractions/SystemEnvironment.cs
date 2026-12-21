using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;

namespace TechKit.Core.Abstractions;

/// <summary>Implementação de <see cref="ISystemEnvironment"/> baseada no sistema operacional real.</summary>
public sealed class SystemEnvironment : ISystemEnvironment
{
    public bool IsWindows => OperatingSystem.IsWindows();

    public bool IsAdministrator
    {
        get
        {
            if (!IsWindows)
            {
                // Em Linux/macOS o equivalente é o UID 0; usado apenas em diagnóstico.
                return Environment.UserName == "root";
            }

            try
            {
                using var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }

    public string TemporaryDirectory => Path.Combine(Path.GetTempPath(), "TechKit");

    public string? FindExecutable(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);

        if (Path.IsPathRooted(fileName))
        {
            return File.Exists(fileName) ? fileName : null;
        }

        var pathVariable = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
        var extensions = IsWindows
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".EXE;.CMD;.BAT;.COM")
                .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : [string.Empty];

        foreach (var directory in pathVariable.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            var trimmedDirectory = directory.Trim().Trim('"');
            if (trimmedDirectory.Length == 0)
            {
                continue;
            }

            foreach (var extension in CandidateNames(fileName, extensions))
            {
                var candidate = Path.Combine(trimmedDirectory, extension);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        if (IsWindows)
        {
            // winget/app execution aliases ficam aqui mesmo se o PATH do serviço não incluir WindowsApps.
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if (!string.IsNullOrEmpty(localAppData))
            {
                foreach (var extension in CandidateNames(fileName, extensions))
                {
                    var candidate = Path.Combine(localAppData, "Microsoft", "WindowsApps", extension);
                    if (File.Exists(candidate))
                    {
                        return candidate;
                    }
                }
            }
        }

        return null;
    }

    public void OpenUrl(string url)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Apenas URLs https podem ser abertas: '{url}'.");
        }

        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true },
            };
            process.Start();
        }
        catch (Win32Exception ex)
        {
            throw new InvalidOperationException($"Não foi possível abrir a URL '{url}': {ex.Message}", ex);
        }
    }

    private static IEnumerable<string> CandidateNames(string fileName, string[] extensions)
    {
        yield return fileName;

        foreach (var extension in extensions)
        {
            var normalized = extension.StartsWith('.') ? extension : "." + extension;
            yield return fileName + normalized;
        }
    }
}
