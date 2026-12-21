namespace TechKit.Core.Catalog;

/// <summary>Erro ao carregar o catálogo YAML (arquivo inválido, ausente ou malformado).</summary>
public sealed class CatalogException : Exception
{
    public CatalogException(string message)
        : base(message)
    {
    }

    public CatalogException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
