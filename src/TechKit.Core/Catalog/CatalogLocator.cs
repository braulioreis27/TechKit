namespace TechKit.Core.Catalog;

/// <summary>Localiza o diretório <c>catalog/</c> do repositório/instalação.</summary>
public static class CatalogLocator
{
    /// <summary>Variável de ambiente que sobrescreve a descoberta automática.</summary>
    public const string EnvironmentVariable = "TECHKIT_CATALOG";

    /// <summary>
    /// Procura o catálogo em: caminho explícito, variável de ambiente, diretório atual e
    /// diretório do executável (subindo até 10 níveis).
    /// </summary>
    public static string FindCatalogDirectory(string? explicitDirectory = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitDirectory))
        {
            return EnsureValid(explicitDirectory);
        }

        var fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return EnsureValid(fromEnvironment);
        }

        foreach (var start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var found = SearchUpwards(start);
            if (found is not null)
            {
                return found;
            }
        }

        throw new CatalogException(
            $"Diretório 'catalog' não encontrado. Informe --catalog, defina {EnvironmentVariable} " +
            "ou execute a partir do repositório TechKit.");
    }

    private static string SearchUpwards(string startDirectory)
    {
        var current = new DirectoryInfo(startDirectory);
        for (var depth = 0; current is not null && depth < 10; depth++, current = current.Parent)
        {
            var candidate = Path.Combine(current.FullName, "catalog");
            if (IsCatalogDirectory(candidate))
            {
                return candidate;
            }

            // Também aceita apontar diretamente para dentro de uma pasta catalog.
            if (string.Equals(current.Name, "catalog", StringComparison.OrdinalIgnoreCase)
                && IsCatalogDirectory(current.FullName))
            {
                return current.FullName;
            }
        }

        return string.Empty;
    }

    private static string EnsureValid(string directory)
    {
        if (!Directory.Exists(directory))
        {
            throw new CatalogException($"Diretório de catálogo não encontrado: '{directory}'.");
        }

        if (!IsCatalogDirectory(directory))
        {
            throw new CatalogException(
                $"O diretório '{directory}' não contém um catálogo TechKit válido (esperado _retired.yaml e *.yaml).");
        }

        return directory;
    }

    private static bool IsCatalogDirectory(string directory)
    {
        if (!Directory.Exists(directory))
        {
            return false;
        }

        var hasRetired = File.Exists(Path.Combine(directory, "_retired.yaml"));
        var hasCategory = Directory.EnumerateFiles(directory, "*.yaml", SearchOption.TopDirectoryOnly)
            .Any(static file => !Path.GetFileName(file).StartsWith('_'));
        return hasRetired && hasCategory;
    }
}
