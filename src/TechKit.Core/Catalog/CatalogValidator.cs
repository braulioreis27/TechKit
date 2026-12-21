using System.Globalization;
using System.Text.RegularExpressions;
using TechKit.Core.Kits;

namespace TechKit.Core.Catalog;

/// <summary>Resultado da validação semântica do catálogo.</summary>
public sealed class CatalogValidationResult
{
    public CatalogValidationResult(IReadOnlyList<string> errors)
    {
        Errors = errors;
    }

    public IReadOnlyList<string> Errors { get; }

    public bool IsValid => Errors.Count == 0;
}

/// <summary>Valida regras editoriais e de integridade do catálogo (equivalente ao validador Python).</summary>
public static partial class CatalogValidator
{
    private static readonly HashSet<string> DeniedFragments = new(StringComparer.OrdinalIgnoreCase)
    {
        "terabox",
        "massgrave",
        "bios-pw",
        "activation-scripts",
    };

    // IDs "versionados" que são, na prática, linha de produto (não pin de patch).
    private static readonly HashSet<string> AllowedVersionedWingetIds = new(StringComparer.Ordinal)
    {
        "Microsoft.DotNet.DesktopRuntime.10",
        "EclipseAdoptium.Temurin.25.JRE",
        "Microsoft.VCRedist.2015+.x64",
        "Microsoft.VCRedist.2015+.x86",
        "SublimeHQ.SublimeText.4",
        "PrimateLabs.Geekbench.6",
    };

    public static CatalogValidationResult Validate(CatalogData catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var errors = new List<string>();
        var itemIds = new HashSet<string>(StringComparer.Ordinal);
        var wingetIds = new Dictionary<string, string>(StringComparer.Ordinal);
        var chocoIds = new Dictionary<string, string>(StringComparer.Ordinal);
        var categoryIds = new HashSet<string>(StringComparer.Ordinal);

        if (catalog.Categories.Count == 0)
        {
            errors.Add("Nenhuma categoria encontrada no catálogo.");
        }

        foreach (var category in catalog.Categories)
        {
            if (string.IsNullOrWhiteSpace(category.Id) || !SlugRegex().IsMatch(category.Id))
            {
                errors.Add($"Categoria com id inválido: '{category.Id}'.");
            }
            else if (!categoryIds.Add(category.Id))
            {
                errors.Add($"Categoria duplicada: '{category.Id}'.");
            }

            if (string.IsNullOrWhiteSpace(category.Name))
            {
                errors.Add($"Categoria '{category.Id}' sem nome.");
            }

            if (category.Items.Count == 0)
            {
                errors.Add($"Categoria '{category.Id}' sem itens.");
            }

            foreach (var item in category.Items)
            {
                ValidateItem(category.Id, item, errors, itemIds, wingetIds, chocoIds);
            }
        }

        foreach (var retired in catalog.Retired)
        {
            ValidateRetired(retired, errors, itemIds, catalog);
        }

        var kitIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var kit in catalog.Kits)
        {
            ValidateKit(kit, errors, kitIds, itemIds);
        }

        return new CatalogValidationResult(errors);
    }

    private static void ValidateItem(
        string categoryId,
        CatalogItem item,
        List<string> errors,
        HashSet<string> itemIds,
        Dictionary<string, string> wingetIds,
        Dictionary<string, string> chocoIds)
    {
        var where = $"{categoryId}:{item.Id}";

        if (string.IsNullOrWhiteSpace(item.Id) || !SlugRegex().IsMatch(item.Id))
        {
            errors.Add($"{where}: id fora do padrão slug.");
        }
        else if (!itemIds.Add(item.Id))
        {
            errors.Add($"{where}: id duplicado.");
        }

        if (string.IsNullOrWhiteSpace(item.Name))
        {
            errors.Add($"{where}: nome obrigatório.");
        }

        if (!IsHttpsUrl(item.Homepage))
        {
            errors.Add($"{where}: homepage deve ser uma URL https válida.");
        }

        if (!string.IsNullOrWhiteSpace(item.Download) && !IsHttpsUrl(item.Download))
        {
            errors.Add($"{where}: download deve ser uma URL https válida.");
        }

        if (!string.IsNullOrWhiteSpace(item.Sha256) && !Sha256Regex().IsMatch(item.Sha256))
        {
            errors.Add($"{where}: sha256 inválido (esperado 64 caracteres hexadecimais minúsculos).");
        }

        foreach (var url in new[] { item.Homepage, item.Download })
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                continue;
            }

            if (DeniedFragments.Any(fragment => url.Contains(fragment, StringComparison.OrdinalIgnoreCase)))
            {
                errors.Add($"{where}: URL em host/fragmento proibido: {url}.");
            }
        }

        if (!string.IsNullOrWhiteSpace(item.Winget))
        {
            if (!WingetIdRegex().IsMatch(item.Winget))
            {
                errors.Add($"{where}: id winget inválido ({item.Winget}).");
            }

            if (!wingetIds.TryAdd(item.Winget, where))
            {
                errors.Add($"{where}: id winget duplicado com {wingetIds[item.Winget]} ({item.Winget}).");
            }

            if (VersionedWingetRegex().IsMatch(item.Winget)
                && !AllowedVersionedWingetIds.Contains(item.Winget))
            {
                errors.Add($"{where}: id winget com versão fixa ({item.Winget}); use o ID sem versão.");
            }
        }

        if (!string.IsNullOrWhiteSpace(item.Choco))
        {
            if (!ChocoIdRegex().IsMatch(item.Choco))
            {
                errors.Add($"{where}: id Chocolatey inválido ({item.Choco}).");
            }

            if (!chocoIds.TryAdd(item.Choco, where))
            {
                errors.Add($"{where}: id Chocolatey duplicado com {chocoIds[item.Choco]} ({item.Choco}).");
            }
        }
    }

    private static void ValidateRetired(
        RetiredSoftware retired,
        List<string> errors,
        HashSet<string> itemIds,
        CatalogData catalog)
    {
        var where = $"_retired:{retired.Id}";
        if (string.IsNullOrWhiteSpace(retired.Id))
        {
            errors.Add($"{where}: id obrigatório.");
        }

        if (itemIds.Contains(retired.Id))
        {
            errors.Add($"{where}: item aposentado ainda está ativo no catálogo.");
        }

        if (string.IsNullOrWhiteSpace(retired.Name))
        {
            errors.Add($"{where}: nome obrigatório.");
        }

        if (string.IsNullOrWhiteSpace(retired.Reason))
        {
            errors.Add($"{where}: motivo obrigatório.");
        }

        if (!DateRegex().IsMatch(retired.Since ?? string.Empty))
        {
            errors.Add($"{where}: since deve ser YYYY ou YYYY-MM-DD.");
        }
        else if (retired.Since!.Length == 10
                 && !DateOnly.TryParseExact(
                     retired.Since,
                     "yyyy-MM-dd",
                     CultureInfo.InvariantCulture,
                     DateTimeStyles.None,
                     out _))
        {
            errors.Add($"{where}: data inválida em since ({retired.Since}).");
        }

        if (retired.ReplacedBy is null)
        {
            errors.Add($"{where}: replaced_by deve ser uma lista.");
            return;
        }

        foreach (var replacement in retired.ReplacedBy)
        {
            if (string.Equals(replacement, retired.Id, StringComparison.Ordinal))
            {
                errors.Add($"{where}: não pode substituir a si mesmo.");
            }
            else if (catalog.ItemsById.Count > 0 && !catalog.ItemsById.ContainsKey(replacement))
            {
                errors.Add($"{where}: replaced_by aponta para item inexistente: '{replacement}'.");
            }
        }
    }

    private static void ValidateKit(
        KitDefinition kit,
        List<string> errors,
        HashSet<string> kitIds,
        HashSet<string> itemIds)
    {
        var where = $"kit:{kit.Id}";
        if (string.IsNullOrWhiteSpace(kit.Id) || !SlugRegex().IsMatch(kit.Id))
        {
            errors.Add($"{where}: id inválido.");
        }
        else if (!kitIds.Add(kit.Id))
        {
            errors.Add($"{where}: id duplicado.");
        }

        if (string.IsNullOrWhiteSpace(kit.Name))
        {
            errors.Add($"{where}: nome obrigatório.");
        }

        if (kit.Items is null || kit.Items.Count == 0)
        {
            errors.Add($"{where}: kit sem itens.");
            return;
        }

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var itemId in kit.Items)
        {
            if (!seen.Add(itemId))
            {
                errors.Add($"{where}: item repetido ('{itemId}').");
            }

            if (itemIds.Count > 0 && !itemIds.Contains(itemId))
            {
                errors.Add($"{where}: item inexistente ('{itemId}').");
            }
        }
    }

    private static bool IsHttpsUrl(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri)
        && string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
        && !string.IsNullOrWhiteSpace(uri.Host);

    [GeneratedRegex("^[a-z0-9]+(?:-[a-z0-9]+)*$", RegexOptions.CultureInvariant)]
    private static partial Regex SlugRegex();

    [GeneratedRegex("^[A-Za-z0-9][A-Za-z0-9._+-]+$", RegexOptions.CultureInvariant)]
    private static partial Regex WingetIdRegex();

    [GeneratedRegex("^[a-z0-9][a-z0-9.\\-]+$", RegexOptions.CultureInvariant)]
    private static partial Regex ChocoIdRegex();

    [GeneratedRegex("\\.[0-9]+(?:\\.[0-9]+)?$", RegexOptions.CultureInvariant)]
    private static partial Regex VersionedWingetRegex();

    [GeneratedRegex("^[0-9a-f]{64}$", RegexOptions.CultureInvariant)]
    private static partial Regex Sha256Regex();

    [GeneratedRegex("^\\d{4}(-\\d{2}-\\d{2})?$", RegexOptions.CultureInvariant)]
    private static partial Regex DateRegex();
}
