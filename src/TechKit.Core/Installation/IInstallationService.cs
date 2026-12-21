using TechKit.Core.Catalog;
using TechKit.Core.Kits;

namespace TechKit.Core.Installation;

/// <summary>Contrato de instalação usado pela UI, CLI e testes.</summary>
public interface IInstallationService
{
    /// <summary>Instala um item do catálogo seguindo as opções informadas.</summary>
    Task<InstallResult> InstallItemAsync(
        CatalogItem item,
        InstallOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>Instala todos os itens de um kit na ordem definida.</summary>
    Task<KitInstallResult> InstallKitAsync(
        KitDefinition kit,
        InstallOptions options,
        CancellationToken cancellationToken = default);

    /// <summary>Instala uma lista de itens em sequência.</summary>
    Task<IReadOnlyList<InstallResult>> InstallItemsAsync(
        IEnumerable<CatalogItem> items,
        InstallOptions options,
        CancellationToken cancellationToken = default);
}
