using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using TechKit.Core;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Diagnostics;
using TechKit.Core.Kits;

namespace TechKit.Cli;

/// <summary>Erro de uso da linha de comando (argumentos inválidos).</summary>
internal sealed class CliUsageException : Exception
{
    public CliUsageException(string message)
        : base(message)
    {
    }
}

/// <summary>Ponto de entrada da CLI do TechKit (Fase 2).</summary>
internal static partial class Program
{
    /// <summary>Versão da CLI, lida do assembly (definida em <c>Directory.Build.props</c>).</summary>
    internal static string CliVersion { get; } = ResolveVersion();

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static string ResolveVersion()
    {
        var informational = typeof(Program).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(informational))
        {
            var plusIndex = informational.IndexOf('+', StringComparison.Ordinal);
            return plusIndex >= 0 ? informational[..plusIndex] : informational;
        }

        return typeof(Program).Assembly.GetName().Version?.ToString(3) ?? "0.0.0";
    }

    [SuppressMessage(
        "Design",
        "CA1031:Do not catch general exception types",
        Justification = "CLI de linha de comando converte qualquer falha não tratada em mensagem e código de saída.")]
    private static async Task<int> Main(string[] args)
    {
        try
        {
            return await RunAsync(args).ConfigureAwait(false);
        }
        catch (CliUsageException ex)
        {
            Console.Error.WriteLine($"Uso inválido: {ex.Message}");
            return 2;
        }
        catch (CatalogException ex)
        {
            Console.Error.WriteLine($"Erro de catálogo: {ex.Message}");
            return 1;
        }
        catch (OperationCanceledException)
        {
            Console.Error.WriteLine("Operação cancelada.");
            return 130;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Erro: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> RunAsync(string[] args)
    {
        if (args.Length == 0)
        {
            PrintHelp();
            return 0;
        }

        var (catalogDirectory, remaining) = ExtractCatalogOption(args);
        if (remaining.Length == 0)
        {
            PrintHelp();
            return 0;
        }

        var command = remaining[0].ToLowerInvariant();
        var rest = remaining[1..];

        if (command is "help" or "--help" or "-h")
        {
            PrintHelp();
            return 0;
        }

        if (rest.Any(static arg => arg is "--help" or "-h"))
        {
            PrintHelp();
            return 0;
        }

        switch (command)
        {
            case "version":
            case "--version":
            case "-v":
                Console.WriteLine($"TechKit CLI {CliVersion} (.NET {Environment.Version})");
                return 0;

            case "list":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunList(catalog, rest);
                }

            case "categories":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunCategories(catalog, rest);
                }

            case "search":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunSearch(catalog, rest);
                }

            case "kits":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunKits(catalog, rest);
                }

            case "kit":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunKit(catalog, rest);
                }

            case "show":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunShow(catalog, rest);
                }

            case "validate":
                {
                    var (catalog, _) = LoadCatalog(catalogDirectory);
                    return RunValidate(catalog, rest);
                }

            case "doctor":
                {
                    var (catalog, directory) = LoadCatalog(catalogDirectory);
                    return await RunDoctorAsync(catalog, directory, rest).ConfigureAwait(false);
                }

            case "install":
                return await RunInstallAsync(catalogDirectory, rest).ConfigureAwait(false);

            case "upgrade":
            case "update":
                return await RunUpgradeAsync(rest).ConfigureAwait(false);

            default:
                Console.Error.WriteLine($"Comando desconhecido: '{remaining[0]}'.");
                PrintHelp();
                return 2;
        }
    }

    private static (string? CatalogDirectory, string[] Remaining) ExtractCatalogOption(string[] args)
    {
        string? catalogDirectory = null;
        var remaining = new List<string>(args.Length);

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--catalog")
            {
                if (i + 1 >= args.Length)
                {
                    throw new CliUsageException("--catalog requer o caminho de um diretório.");
                }

                catalogDirectory = args[++i];
            }
            else if (arg.StartsWith("--catalog=", StringComparison.Ordinal))
            {
                catalogDirectory = arg["--catalog=".Length..];
            }
            else
            {
                remaining.Add(arg);
            }
        }

        return (catalogDirectory, [.. remaining]);
    }

    private static (CatalogData Catalog, string Directory) LoadCatalog(string? catalogDirectory)
    {
        var directory = CatalogLocator.FindCatalogDirectory(catalogDirectory);
        var catalog = new CatalogLoader().LoadFromDirectory(directory);
        return (catalog, directory);
    }

    private static int RunList(CatalogData catalog, string[] args)
    {
        string? categoryFilter = null;
        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (arg == "--category")
            {
                if (i + 1 >= args.Length)
                {
                    throw new CliUsageException("--category requer um id de categoria.");
                }

                categoryFilter = args[++i];
            }
            else if (arg.StartsWith("--category=", StringComparison.Ordinal))
            {
                categoryFilter = arg["--category=".Length..];
            }
            else
            {
                throw new CliUsageException($"Opção inválida para list: '{arg}'.");
            }
        }

        IEnumerable<CatalogCategory> categories = catalog.Categories;
        if (categoryFilter is not null)
        {
            if (!catalog.TryGetCategory(categoryFilter, out var category))
            {
                Console.Error.WriteLine($"Categoria não encontrada: '{categoryFilter}'.");
                return 1;
            }

            categories = [category];
        }

        foreach (var category in categories)
        {
            Console.WriteLine($"## {category.Name} ({category.Id})");
            foreach (var item in category.Items)
            {
                Console.WriteLine($"  {item.Id,-32} {item.Name,-38} {FormatPackages(item)}");
            }
        }

        return 0;
    }

    private static int RunCategories(CatalogData catalog, string[] args)
    {
        RequireNoArguments("categories", args);

        Console.WriteLine($"{"ID",-32} {"ITENS",5}  NOME");
        foreach (var category in catalog.Categories)
        {
            Console.WriteLine($"{category.Id,-32} {category.Items.Count,5}  {category.Name}");
        }

        return 0;
    }

    private static int RunSearch(CatalogData catalog, string[] args)
    {
        if (args.Length == 0)
        {
            throw new CliUsageException("search requer um termo de busca.");
        }

        var term = string.Join(' ', args);
        var matches = new List<(CatalogCategory Category, CatalogItem Item)>();
        foreach (var category in catalog.Categories)
        {
            foreach (var item in category.Items)
            {
                if (Matches(item, term))
                {
                    matches.Add((category, item));
                }
            }
        }

        if (matches.Count == 0)
        {
            Console.WriteLine($"Nenhum item encontrado para '{term}'.");
            return 0;
        }

        Console.WriteLine($"{matches.Count} item(ns) encontrado(s) para '{term}':");
        foreach (var (category, item) in matches)
        {
            Console.WriteLine($"  {category.Id}/{item.Id} — {item.Name} [{FormatPackages(item)}]");
        }

        return 0;
    }

    private static bool Matches(CatalogItem item, string term) =>
        Contains(item.Id, term)
        || Contains(item.Name, term)
        || Contains(item.Notes, term)
        || Contains(item.Winget, term)
        || Contains(item.Choco, term)
        || (item.Tags?.Any(tag => Contains(tag, term)) ?? false);

    private static bool Contains(string? value, string term) =>
        !string.IsNullOrWhiteSpace(value) && value.Contains(term, StringComparison.OrdinalIgnoreCase);

    private static int RunKits(CatalogData catalog, string[] args)
    {
        RequireNoArguments("kits", args);

        if (catalog.Kits.Count == 0)
        {
            Console.WriteLine("Nenhum kit definido no catálogo.");
            return 0;
        }

        Console.WriteLine($"{"ID",-28} {"ITENS",5}  NOME");
        foreach (var kit in catalog.Kits)
        {
            Console.WriteLine($"{kit.Id,-28} {kit.Items.Count,5}  {kit.Name}");
            if (!string.IsNullOrWhiteSpace(kit.Description))
            {
                Console.WriteLine($"  {kit.Description}");
            }
        }

        return 0;
    }

    private static int RunKit(CatalogData catalog, string[] args)
    {
        if (args.Length != 1)
        {
            throw new CliUsageException("kit requer o id de um kit.");
        }

        if (!catalog.TryGetKit(args[0], out var kit))
        {
            Console.Error.WriteLine($"Kit não encontrado: '{args[0]}'.");
            return 1;
        }

        Console.WriteLine($"{kit.Name} ({kit.Id})");
        if (!string.IsNullOrWhiteSpace(kit.Description))
        {
            Console.WriteLine(kit.Description);
        }

        Console.WriteLine();
        foreach (var itemId in kit.Items)
        {
            if (catalog.TryGetItem(itemId, out var item))
            {
                Console.WriteLine($"  {item.Id,-32} {item.Name,-38} {FormatPackages(item)}");
            }
            else
            {
                Console.WriteLine($"  {itemId,-32} (item inexistente no catálogo)");
            }
        }

        return 0;
    }

    private static int RunShow(CatalogData catalog, string[] args)
    {
        if (args.Length != 1)
        {
            throw new CliUsageException("show requer o id de um item.");
        }

        var id = args[0];
        if (catalog.TryGetItem(id, out var item))
        {
            var categoryName = catalog.Categories
                .FirstOrDefault(category => category.Items.Any(candidate => candidate.Id == id))?.Id ?? "-";

            Console.WriteLine($"{item.Name} ({item.Id})");
            Line("Categoria", categoryName);
            Line("Homepage", item.Homepage);
            Line("winget", item.Winget);
            Line("Chocolatey", item.Choco);
            Line("Download direto", item.Download);
            if (item.DownloadArgs is { Count: > 0 })
            {
                Line("Argumentos", string.Join(' ', item.DownloadArgs));
            }

            Line("SHA-256", item.Sha256);
            Line("Requer administrador", item.RequiresAdmin ? "sim" : "não");
            Line("Subcategoria", item.Subcategory);
            Line("Tags", item.Tags is { Count: > 0 } ? string.Join(", ", item.Tags) : null);
            Line("Notas", item.Notes);
            return 0;
        }

        var retired = catalog.Retired.FirstOrDefault(candidate =>
            string.Equals(candidate.Id, id, StringComparison.Ordinal));
        if (retired is not null)
        {
            Console.WriteLine($"{retired.Name} ({retired.Id}) — DESCONTINUADO");
            Line("Desde", retired.Since);
            Line("Motivo", retired.Reason);
            Line(
                "Substituído por",
                retired.ReplacedBy.Count > 0 ? string.Join(", ", retired.ReplacedBy) : null);
            return 0;
        }

        Console.Error.WriteLine($"Item não encontrado no catálogo: '{id}'.");
        return 1;
    }

    private static int RunValidate(CatalogData catalog, string[] args)
    {
        RequireNoArguments("validate", args);

        var result = CatalogValidator.Validate(catalog);
        if (!result.IsValid)
        {
            Console.Error.WriteLine($"{result.Errors.Count} erro(s) encontrado(s) no catálogo:");
            foreach (var error in result.Errors)
            {
                Console.Error.WriteLine($"  - {error}");
            }

            return 1;
        }

        Console.WriteLine(
            string.Create(
                CultureInfo.InvariantCulture,
                $"Catálogo válido: {catalog.AllItems.Count} itens ativos em {catalog.Categories.Count} categorias, " +
                $"{catalog.Kits.Count} kits, {catalog.Retired.Count} descontinuados."));
        return 0;
    }

    private static async Task<int> RunDoctorAsync(CatalogData catalog, string catalogDirectory, string[] args)
    {
        var asJson = false;
        foreach (var arg in args)
        {
            if (arg == "--json")
            {
                asJson = true;
            }
            else
            {
                throw new CliUsageException($"Opção inválida para doctor: '{arg}'.");
            }
        }

        var inspector = new EnvironmentInspector(new ProcessRunner(), new SystemEnvironment());
        var report = await inspector.InspectAsync(catalog, catalogDirectory).ConfigureAwait(false);

        if (asJson)
        {
            Console.WriteLine(JsonSerializer.Serialize(report, JsonOptions));
            return 0;
        }

        Console.WriteLine("Diagnóstico TechKit");
        Line("Windows", report.IsWindows ? "sim" : "não");
        Line("Administrador", report.IsAdministrator ? "sim" : "não");
        Line(
            "winget",
            report.WingetPath is null ? "não encontrado" : $"{report.WingetVersion ?? "versão desconhecida"} ({report.WingetPath})");
        Line(
            "Chocolatey",
            report.ChocolateyPath is null
                ? "não encontrado"
                : $"{report.ChocolateyVersion ?? "versão desconhecida"} ({report.ChocolateyPath})");
        Line("Catálogo", $"{report.CatalogDirectory} ({report.ActiveItems} itens, {report.WingetItems} winget, {report.ChocolateyItems} choco)");
        return 0;
    }

    private static void RequireNoArguments(string command, string[] args)
    {
        if (args.Length > 0)
        {
            throw new CliUsageException($"{command} não aceita argumentos: '{args[0]}'.");
        }
    }

    private static string FormatPackages(CatalogItem item)
    {
        var parts = new List<string>(4);
        if (!string.IsNullOrWhiteSpace(item.Winget))
        {
            parts.Add($"winget:{item.Winget}");
        }

        if (!string.IsNullOrWhiteSpace(item.Choco))
        {
            parts.Add($"choco:{item.Choco}");
        }

        if (!string.IsNullOrWhiteSpace(item.Download))
        {
            parts.Add("download direto");
        }

        if (parts.Count == 0)
        {
            parts.Add("site oficial");
        }

        return string.Join(" | ", parts);
    }

    private static void Line(string label, string? value) =>
        Console.WriteLine($"  {label,-22}: {(string.IsNullOrWhiteSpace(value) ? "-" : value)}");

    private static void PrintHelp()
    {
        Console.WriteLine(
            $"""
            TechKit CLI {CliVersion} — instalador de softwares para Windows

            Uso: techkit [--catalog <dir>] <comando> [opções]

            Comandos:
              version                       Mostra a versão da CLI
              list [--category <id>]        Lista itens do catálogo
              categories                    Lista categorias e quantidade de itens
              search <termo>                Procura itens por id, nome, pacote, tags ou notas
              kits                          Lista kits (perfis) de instalação
              kit <id>                      Mostra os itens de um kit
              show <id>                     Detalha um item (ou um descontinuado em _retired.yaml)
              doctor [--json]               Diagnostica SO, privilégios, winget, Chocolatey e catálogo
              validate                      Valida regras do catálogo
              install [opções] <ids...>     Instala itens (winget → Chocolatey → download → site)
                         [--kit <id>]       Inclui os itens de um kit
                         [--manager <m>]    auto | winget | choco | download | site
                         [--dry-run]        Apenas mostra o plano, sem executar nada
                         [--yes]            Confirma automaticamente download/abertura de site
                         [--continue-on-error]  Em kits/listas, segue após uma falha
              upgrade [--json]              Lista atualizações disponíveis (winget)
                         [--all]            Atualiza todos os pacotes (pede confirmação)
                         [--id <pacote>]    Atualiza um pacote específico (ou informe o id)
                         [--yes]            Confirma automaticamente (com --all ou --id)
              update                        Alias de upgrade
              help                          Mostra esta ajuda

            Opções globais:
              --catalog <dir>               Diretório do catálogo (padrão: descoberta automática)

            Variável de ambiente:
              TECHKIT_CATALOG               Sobrescreve o diretório do catálogo

            Exemplos:
              techkit list --category comunicacao
              techkit search teams
              techkit show skype
              techkit doctor
              techkit install google-chrome 7-zip --yes
              techkit install --kit essenciais-clientes --dry-run
              techkit install whatsapp --manager site
              techkit upgrade
              techkit upgrade --all --yes
              techkit upgrade --id Mozilla.Firefox
            """);
    }
}
