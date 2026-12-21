using TechKit.Core.Abstractions;

namespace TechKit.Core.Packages;

/// <summary>Monta os comandos de instalação com argumentos fixos e não interpolados em shell.</summary>
public static class PackageManagerCommands
{
    /// <summary>Tempo máximo padrão para uma instalação via gerenciador (downloads grandes inclusos).</summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(30);

    public static ProcessRequest BuildWingetInstall(string packageId, TimeSpan? timeout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);

        return new ProcessRequest(
            "winget",
            [
                "install",
                "--id",
                packageId,
                "--exact",
                "--silent",
                "--accept-package-agreements",
                "--accept-source-agreements",
                "--disable-interactivity",
            ],
            timeout ?? DefaultTimeout);
    }

    public static ProcessRequest BuildChocolateyInstall(string packageId, TimeSpan? timeout = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);

        return new ProcessRequest(
            "choco",
            [
                "install",
                packageId,
                "--yes",
                "--no-progress",
            ],
            timeout ?? DefaultTimeout);
    }
}
