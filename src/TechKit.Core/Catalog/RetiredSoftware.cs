namespace TechKit.Core.Catalog;

/// <summary>Software descontinuado mantido apenas para rastreabilidade em <c>catalog/_retired.yaml</c>.</summary>
public sealed class RetiredSoftware
{
    /// <summary>Identificador slug do software.</summary>
    public required string Id { get; init; }

    /// <summary>Nome do software.</summary>
    public required string Name { get; init; }

    /// <summary>Data (YYYY-MM-DD) ou ano (YYYY) da descontinuação.</summary>
    public required string Since { get; init; }

    /// <summary>Motivo pelo qual o item saiu do catálogo ativo.</summary>
    public required string Reason { get; init; }

    /// <summary>IDs de itens ativos que substituem este software.</summary>
    public required IReadOnlyList<string> ReplacedBy { get; init; }
}
