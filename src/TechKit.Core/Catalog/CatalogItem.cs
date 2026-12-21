namespace TechKit.Core.Catalog;

/// <summary>Software instalável listado no catálogo do TechKit.</summary>
public sealed class CatalogItem
{
    /// <summary>Identificador único (slug) usado em kits e no <c>link-status.json</c>.</summary>
    public required string Id { get; init; }

    /// <summary>Nome exibido na interface.</summary>
    public required string Name { get; init; }

    /// <summary>Página oficial de download (sempre HTTPS).</summary>
    public required string Homepage { get; init; }

    /// <summary>ID exato do pacote no winget, quando disponível.</summary>
    public string? Winget { get; init; }

    /// <summary>ID do pacote no Chocolatey, quando disponível.</summary>
    public string? Choco { get; init; }

    /// <summary>URL direta de download do instalador (opcional, sempre HTTPS).</summary>
    public string? Download { get; init; }

    /// <summary>Argumentos de instalação silenciosa para o instalador baixado.</summary>
    public IReadOnlyList<string>? DownloadArgs { get; init; }

    /// <summary>Hash SHA-256 esperado do arquivo baixado (hexadecimal, minúsculo).</summary>
    public string? Sha256 { get; init; }

    /// <summary>Indica que a instalação exige privilégios administrativos.</summary>
    public bool RequiresAdmin { get; init; }

    /// <summary>Agrupamento opcional dentro da categoria.</summary>
    public string? Subcategory { get; init; }

    /// <summary>Nota curta exibida ao usuário (ex.: observações de manutenção).</summary>
    public string? Notes { get; init; }

    /// <summary>Tags livres para busca e filtros.</summary>
    public IReadOnlyList<string>? Tags { get; init; }
}
