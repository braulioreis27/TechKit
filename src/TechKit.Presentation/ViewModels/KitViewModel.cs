using TechKit.Core.Catalog;
using TechKit.Core.Kits;

namespace TechKit.Presentation.ViewModels;

/// <summary>Opção do filtro de categorias ("Todas" tem Id nulo).</summary>
public sealed record CategoryFilterViewModel(string? Id, string Name);

/// <summary>Kit (perfil de instalação) exibido na aba de kits.</summary>
public sealed class KitViewModel
{
    public KitViewModel(
        KitDefinition definition,
        IReadOnlyList<CatalogItem> items,
        IReadOnlyList<string>? missingItemIds = null)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(items);
        Definition = definition;
        Items = items;
        MissingItemIds = missingItemIds ?? [];
    }

    public KitDefinition Definition { get; }

    public string Id => Definition.Id;

    public string Name => Definition.Name;

    public string Description => Definition.Description ?? string.Empty;

    /// <summary>Itens do kit resolvidos no catálogo, na ordem definida.</summary>
    public IReadOnlyList<CatalogItem> Items { get; }

    /// <summary>IDs presentes na definição do kit que não existem no catálogo.</summary>
    public IReadOnlyList<string> MissingItemIds { get; }

    public bool HasMissingItems => MissingItemIds.Count > 0;

    public string ItemsDisplay =>
        Items.Count == 0
            ? "Sem itens"
            : $"{Items.Count} itens: {string.Join(", ", Items.Select(static item => item.Name))}";

    public string MissingItemsDisplay =>
        HasMissingItems
            ? $"Itens ausentes no catálogo (serão reportados como falha): {string.Join(", ", MissingItemIds)}"
            : string.Empty;
}

/// <summary>Evento da sessão exibido na aba Atividade.</summary>
public sealed record ActivityEntry(string Time, string Target, string Phase, string Message);
