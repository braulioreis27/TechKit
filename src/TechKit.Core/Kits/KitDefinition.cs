namespace TechKit.Core.Kits;

/// <summary>Kit (perfil) de instalação em lote, carregado de <c>catalog/kits/*.yaml</c>.</summary>
public sealed class KitDefinition
{
    /// <summary>Identificador slug do kit.</summary>
    public required string Id { get; init; }

    /// <summary>Nome exibido na interface.</summary>
    public required string Name { get; init; }

    /// <summary>Descrição curta do objetivo do kit.</summary>
    public string? Description { get; init; }

    /// <summary>IDs dos itens do catálogo que compõem o kit.</summary>
    public required IReadOnlyList<string> Items { get; init; }
}
