using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;

namespace TechKit.Core.Packages;

/// <summary>Estratégia escolhida para instalar um item do catálogo.</summary>
public enum PackageManagerKind
{
    /// <summary>Instalação via winget (prioridade máxima).</summary>
    Winget,

    /// <summary>Instalação via Chocolatey.</summary>
    Chocolatey,

    /// <summary>Download direto do instalador com verificação de hash/assinatura.</summary>
    DirectDownload,

    /// <summary>Fallback: abrir a página oficial de download no navegador.</summary>
    OfficialSite,
}

/// <summary>Plano concreto de instalação de um item.</summary>
public sealed record InstallPlan(
    PackageManagerKind Kind,
    string? PackageId,
    string? DownloadUrl = null,
    IReadOnlyList<string>? DownloadArgs = null,
    string? Sha256 = null)
{
    /// <summary>Descrição curta do plano para logs e modo simulação.</summary>
    public string Describe() =>
        Kind switch
        {
            PackageManagerKind.Winget => $"winget install --id={PackageId} -e",
            PackageManagerKind.Chocolatey => $"choco install {PackageId} -y",
            PackageManagerKind.DirectDownload => $"download direto {DownloadUrl}",
            PackageManagerKind.OfficialSite => $"abrir site oficial {DownloadUrl}",
            _ => Kind.ToString(),
        };
}

/// <summary>Disponibilidade dos gerenciadores de pacotes detectada no ambiente.</summary>
public sealed record PackageManagerAvailability(bool WingetAvailable, bool ChocolateyAvailable)
{
    public static PackageManagerAvailability FromEnvironment(ISystemEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(environment);
        return new PackageManagerAvailability(
            WingetAvailable: environment.FindExecutable("winget") is not null,
            ChocolateyAvailable: environment.FindExecutable("choco") is not null);
    }
}

/// <summary>Erro de planejamento quando a estratégia pedida não pode ser usada.</summary>
public sealed class InstallPlanningException : Exception
{
    public InstallPlanningException(string message)
        : base(message)
    {
    }
}

/// <summary>Resolve a estratégia de instalação: winget → Chocolatey → download direto → site oficial.</summary>
public sealed class InstallStrategyResolver
{
    /// <summary>
    /// Escolhe a estratégia para o item.
    /// </summary>
    /// <param name="item">Item do catálogo.</param>
    /// <param name="availability">Gerenciadores disponíveis na máquina.</param>
    /// <param name="forced">
    /// Estratégia obrigatória (opção do usuário/CLI). Nulo usa a ordem padrão de prioridade.
    /// </param>
    public InstallPlan Resolve(
        CatalogItem item,
        PackageManagerAvailability availability,
        PackageManagerKind? forced = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(availability);

        if (forced is { } kind)
        {
            return ResolveForced(item, availability, kind);
        }

        if (!string.IsNullOrWhiteSpace(item.Winget) && availability.WingetAvailable)
        {
            return new InstallPlan(PackageManagerKind.Winget, item.Winget);
        }

        if (!string.IsNullOrWhiteSpace(item.Choco) && availability.ChocolateyAvailable)
        {
            return new InstallPlan(PackageManagerKind.Chocolatey, item.Choco);
        }

        if (!string.IsNullOrWhiteSpace(item.Download))
        {
            return new InstallPlan(
                PackageManagerKind.DirectDownload,
                PackageId: null,
                item.Download,
                item.DownloadArgs ?? [],
                item.Sha256);
        }

        return new InstallPlan(PackageManagerKind.OfficialSite, PackageId: null, DownloadUrl: item.Homepage);
    }

    private static InstallPlan ResolveForced(
        CatalogItem item,
        PackageManagerAvailability availability,
        PackageManagerKind kind)
    {
        switch (kind)
        {
            case PackageManagerKind.Winget:
                if (string.IsNullOrWhiteSpace(item.Winget))
                {
                    throw new InstallPlanningException($"'{item.Name}' não possui pacote winget no catálogo.");
                }

                if (!availability.WingetAvailable)
                {
                    throw new InstallPlanningException("winget não está disponível nesta máquina.");
                }

                return new InstallPlan(PackageManagerKind.Winget, item.Winget);

            case PackageManagerKind.Chocolatey:
                if (string.IsNullOrWhiteSpace(item.Choco))
                {
                    throw new InstallPlanningException($"'{item.Name}' não possui pacote Chocolatey no catálogo.");
                }

                if (!availability.ChocolateyAvailable)
                {
                    throw new InstallPlanningException("Chocolatey (choco) não está disponível nesta máquina.");
                }

                return new InstallPlan(PackageManagerKind.Chocolatey, item.Choco);

            case PackageManagerKind.DirectDownload:
                if (string.IsNullOrWhiteSpace(item.Download))
                {
                    throw new InstallPlanningException($"'{item.Name}' não possui URL de download direto no catálogo.");
                }

                return new InstallPlan(
                    PackageManagerKind.DirectDownload,
                    PackageId: null,
                    item.Download,
                    item.DownloadArgs ?? [],
                    item.Sha256);

            case PackageManagerKind.OfficialSite:
                return new InstallPlan(PackageManagerKind.OfficialSite, PackageId: null, item.Homepage);

            default:
                throw new InstallPlanningException($"Estratégia de instalação desconhecida: {kind}.");
        }
    }
}
