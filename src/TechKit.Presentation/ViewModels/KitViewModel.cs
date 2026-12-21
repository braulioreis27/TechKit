using TechKit.Core.Catalog;
using TechKit.Core.Kits;

namespace TechKit.Presentation.ViewModels;

/// <summary>Opção do filtro de categorias ("Todas" tem Id nulo).</summary>
public sealed record CategoryFilterViewModel(string? Id, string Name);

/// <summary>Kit (perfil de instalação) exibido na aba de kits.</summary>
public sealed class KitViewModel
{
    public KitViewModel(KitDefinition definition, IReadOnlyList<CatalogItem> items)
    {
        ArgumentNullException.ThrowIfNull(definition);
        Definition = definition;
        Items = items;
    }

    public KitDefinition Definition { get; }

    public string Id => Definition.Id;

    public string Name => Definition.Name;

    public string Description => Definition.Description ?? string.Empty;

    public IReadOnlyList<CatalogItem> Items { get; }

    public string ItemsDisplay =>
        Items.Count == 0
            ? "Sem itens"
            : $"{Items.Count} itens: {string.Join(", ", Items.Select(static item => item.Name))}";
}

/// <summary>Evento da sessão exibido na aba Atividade.</summary>
public sealed record ActivityEntry(string Time, string Target, string Phase, string Message);
