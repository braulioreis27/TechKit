namespace TechKit.Core.Catalog;

/// <summary>Categoria do catálogo, carregada de um arquivo <c>catalog/*.yaml</c>.</summary>
public sealed class CatalogCategory
{
    /// <summary>Identificador slug da categoria (também é o nome do arquivo YAML).</summary>
    public required string Id { get; init; }

    /// <summary>Nome exibido na interface.</summary>
    public required string Name { get; init; }

    /// <summary>Itens ativos da categoria, na ordem do catálogo.</summary>
    public required IReadOnlyList<CatalogItem> Items { get; init; }
}
