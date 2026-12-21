using TechKit.Core.Catalog;
using TechKit.Core.Kits;

namespace TechKit.Core;

/// <summary>Conjunto completo carregado de <c>catalog/</c>: categorias, kits e itens aposentados.</summary>
public sealed class CatalogData
{
    private readonly Dictionary<string, CatalogItem> _itemsById;
    private readonly Dictionary<string, CatalogCategory> _categoriesById;
    private readonly Dictionary<string, KitDefinition> _kitsById;

    public CatalogData(
        IReadOnlyList<CatalogCategory> categories,
        IReadOnlyList<KitDefinition> kits,
        IReadOnlyList<RetiredSoftware> retired)
    {
        Categories = categories;
        Kits = kits;
        Retired = retired;

        _itemsById = new Dictionary<string, CatalogItem>(StringComparer.Ordinal);
        _categoriesById = new Dictionary<string, CatalogCategory>(StringComparer.Ordinal);
        foreach (var category in categories)
        {
            _categoriesById[category.Id] = category;
            foreach (var item in category.Items)
            {
                _itemsById[item.Id] = item;
            }
        }

        _kitsById = new Dictionary<string, KitDefinition>(StringComparer.Ordinal);
        foreach (var kit in kits)
        {
            _kitsById.TryAdd(kit.Id, kit);
        }
    }

    public IReadOnlyList<CatalogCategory> Categories { get; }

    public IReadOnlyList<KitDefinition> Kits { get; }

    public IReadOnlyList<RetiredSoftware> Retired { get; }

    public IReadOnlyDictionary<string, CatalogItem> ItemsById => _itemsById;

    public bool TryGetItem(string id, out CatalogItem item) => _itemsById.TryGetValue(id, out item!);

    public CatalogItem GetItem(string id) =>
        _itemsById.TryGetValue(id, out var item)
            ? item
            : throw new KeyNotFoundException($"Item de catálogo não encontrado: '{id}'.");

    public bool TryGetCategory(string id, out CatalogCategory category) =>
        _categoriesById.TryGetValue(id, out category!);

    public bool TryGetKit(string id, out KitDefinition kit) => _kitsById.TryGetValue(id, out kit!);

    public KitDefinition GetKit(string id) =>
        _kitsById.TryGetValue(id, out var kit)
            ? kit
            : throw new KeyNotFoundException($"Kit não encontrado: '{id}'.");

    /// <summary>Retorna todos os itens ativos em ordem de categoria/arquivo.</summary>
    public IReadOnlyList<CatalogItem> AllItems =>
        Categories.SelectMany(static category => category.Items).ToArray();
}
