using TechKit.Core.Kits;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace TechKit.Core.Catalog;

/// <summary>Carrega o catálogo YAML (<c>catalog/*.yaml</c>, <c>_retired.yaml</c> e <c>kits/*.yaml</c>).</summary>
public sealed class CatalogLoader
{
    private readonly IDeserializer _deserializer;

    public CatalogLoader()
    {
        _deserializer = new DeserializerBuilder()
            .WithNamingConvention(UnderscoredNamingConvention.Instance)
            .IgnoreUnmatchedProperties()
            .Build();
    }

    /// <summary>Carrega todas as categorias, kits e itens aposentados de um diretório de catálogo.</summary>
    public CatalogData LoadFromDirectory(string catalogDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogDirectory);

        if (!Directory.Exists(catalogDirectory))
        {
            throw new CatalogException($"Diretório do catálogo não encontrado: '{catalogDirectory}'.");
        }

        var categories = new List<CatalogCategory>();
        foreach (var file in Directory.EnumerateFiles(catalogDirectory, "*.yaml", SearchOption.TopDirectoryOnly)
                     .OrderBy(static path => path, StringComparer.Ordinal))
        {
            var fileName = Path.GetFileName(file);
            if (fileName.StartsWith('_'))
            {
                continue;
            }

            categories.Add(LoadCategory(file));
        }

        var retired = LoadRetired(Path.Combine(catalogDirectory, "_retired.yaml"));
        var kits = LoadKits(Path.Combine(catalogDirectory, "kits"));

        return new CatalogData(categories, kits, retired);
    }

    private CatalogCategory LoadCategory(string path)
    {
        var dto = DeserializeFile<CategoryDto>(path);
        return new CatalogCategory
        {
            Id = dto.Id ?? string.Empty,
            Name = dto.Name ?? string.Empty,
            Items = (dto.Items ?? []).Select(MapItem).ToArray(),
        };
    }

    private static CatalogItem MapItem(ItemDto dto) =>
        new()
        {
            Id = dto.Id ?? string.Empty,
            Name = dto.Name ?? string.Empty,
            Homepage = dto.Homepage ?? string.Empty,
            Winget = dto.Winget,
            Choco = dto.Choco,
            Download = dto.Download,
            DownloadArgs = dto.DownloadArgs?.ToArray(),
            Sha256 = dto.Sha256,
            RequiresAdmin = dto.RequiresAdmin,
            Subcategory = dto.Subcategory,
            Notes = dto.Notes,
            Tags = dto.Tags?.ToArray(),
        };

    private RetiredSoftware[] LoadRetired(string path)
    {
        if (!File.Exists(path))
        {
            return [];
        }

        var dto = DeserializeFile<RetiredFileDto>(path);
        return (dto.Retired ?? [])
            .Select(
                static item => new RetiredSoftware
                {
                    Id = item.Id ?? string.Empty,
                    Name = item.Name ?? string.Empty,
                    Since = item.Since ?? string.Empty,
                    Reason = item.Reason ?? string.Empty,
                    ReplacedBy = item.ReplacedBy?.ToArray() ?? [],
                })
            .ToArray();
    }

    private List<KitDefinition> LoadKits(string kitsDirectory)
    {
        if (!Directory.Exists(kitsDirectory))
        {
            return [];
        }

        var kits = new List<KitDefinition>();
        foreach (var file in Directory.EnumerateFiles(kitsDirectory, "*.yaml", SearchOption.TopDirectoryOnly)
                     .OrderBy(static path => path, StringComparer.Ordinal))
        {
            var dto = DeserializeFile<KitDto>(file);
            kits.Add(
                new KitDefinition
                {
                    Id = dto.Id ?? string.Empty,
                    Name = dto.Name ?? string.Empty,
                    Description = dto.Description,
                    Items = dto.Items?.ToArray() ?? [],
                });
        }

        return kits;
    }

    private T DeserializeFile<T>(string path)
        where T : class, new()
    {
        try
        {
            var yaml = File.ReadAllText(path);
            var value = _deserializer.Deserialize<T>(yaml);
            return value ?? new T();
        }
        catch (YamlException ex)
        {
            throw new CatalogException($"Erro de sintaxe YAML em '{path}': {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            throw new CatalogException($"Falha ao ler '{path}': {ex.Message}", ex);
        }
    }

    private sealed class CategoryDto
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public List<ItemDto>? Items { get; set; }
    }

    private sealed class ItemDto
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Homepage { get; set; }

        public string? Winget { get; set; }

        public string? Choco { get; set; }

        public string? Download { get; set; }

        public List<string>? DownloadArgs { get; set; }

        public string? Sha256 { get; set; }

        public bool RequiresAdmin { get; set; }

        public string? Subcategory { get; set; }

        public string? Notes { get; set; }

        public List<string>? Tags { get; set; }
    }

    private sealed class RetiredFileDto
    {
        public List<RetiredDto>? Retired { get; set; }
    }

    private sealed class RetiredDto
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Since { get; set; }

        public string? Reason { get; set; }

        public List<string>? ReplacedBy { get; set; }
    }

    private sealed class KitDto
    {
        public string? Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public List<string>? Items { get; set; }
    }
}
