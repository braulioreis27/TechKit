using System.Globalization;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Downloads;
using TechKit.Core.Installation;
using TechKit.Core.Kits;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Security;

namespace TechKit.Cli;

internal static partial class Program
{
    private static async Task<int> RunInstallAsync(string? catalogDirectory, string[] args)
    {
        var kitId = (string?)null;
        PackageManagerKind? forcedManager = null;
        var dryRun = false;
        var assumeYes = false;
        var continueOnError = false;
        var positionalIds = new List<string>();
        var endOfOptions = false;

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            if (endOfOptions)
            {
                positionalIds.Add(arg);
                continue;
            }

            switch (arg)
            {
                case "--":
                    endOfOptions = true;
                    break;

                case "--dry-run":
                    dryRun = true;
                    break;

                case "--yes":
                case "-y":
                    assumeYes = true;
                    break;

                case "--continue-on-error":
                    continueOnError = true;
                    break;

                case "--kit":
                    kitId = RequireOptionValue(args, ref i, "--kit");
                    break;

                case "--manager":
                    forcedManager = ParseManager(RequireOptionValue(args, ref i, "--manager"));
                    break;

                default:
                    if (arg.StartsWith("--kit=", StringComparison.Ordinal))
                    {
                        kitId = arg["--kit=".Length..];
                    }
                    else if (arg.StartsWith("--manager=", StringComparison.Ordinal))
                    {
                        forcedManager = ParseManager(arg["--manager=".Length..]);
                    }
                    else if (arg.StartsWith('-'))
                    {
                        throw new CliUsageException($"Opção desconhecida para install: '{arg}'.");
                    }
                    else
                    {
                        positionalIds.Add(arg);
                    }

                    break;
            }
        }

        var (catalog, _) = LoadCatalog(catalogDirectory);
        var validation = CatalogValidator.Validate(catalog);
        if (!validation.IsValid)
        {
            Console.Error.WriteLine("Catálogo inválido; instalação abortada:");
            foreach (var error in validation.Errors)
            {
                Console.Error.WriteLine($"  - {error}");
            }

            return 1;
        }

        KitDefinition? selectedKit = null;
        if (kitId is not null)
        {
            if (!catalog.TryGetKit(kitId, out selectedKit))
            {
                Console.Error.WriteLine($"Kit não encontrado: '{kitId}'.");
                return 1;
            }
        }

        var selectedItems = new List<CatalogItem>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        if (selectedKit is not null)
        {
            foreach (var itemId in selectedKit.Items)
            {
                if (seen.Add(itemId) && catalog.TryGetItem(itemId, out var item))
                {
                    selectedItems.Add(item);
                }
            }
        }

        foreach (var itemId in positionalIds)
        {
            if (!catalog.TryGetItem(itemId, out var item))
            {
                Console.Error.WriteLine($"Item não encontrado no catálogo: '{itemId}'.");
                return 1;
            }

            if (seen.Add(itemId))
            {
                selectedItems.Add(item);
            }
        }

        if (selectedItems.Count == 0)
        {
            throw new CliUsageException("Informe ao menos um item ou use --kit <id>.");
        }

        var options = new InstallOptions
        {
            DryRun = dryRun,
            ForcedManager = forcedManager,
            ContinueOnError = continueOnError,
            ConfirmAsync = (confirmation, _) => Task.FromResult(ConfirmInstall(confirmation, assumeYes)),
            Progress = new ConsoleProgress(dryRun),
        };

        var environment = new SystemEnvironment();
        var processRunner = new ProcessRunner();
        using var httpClient = SafeDownloader.CreateHttpClient();
        var downloader = new SafeDownloader(httpClient);
        var signatureVerifier = new PowerShellSignatureVerifier(processRunner, environment);

        var (log, logHandle) = OpenOperationLog();
        try
        {
            var service = new InstallationService(
                catalog, environment, processRunner, downloader, signatureVerifier, log);

            using var cts = new CancellationTokenSource();
            ConsoleCancelEventHandler cancelHandler = (_, eventArgs) =>
            {
                eventArgs.Cancel = true;
                cts.Cancel();
            };
            Console.CancelKeyPress += cancelHandler;

            IReadOnlyList<InstallResult> results;
            try
            {
                if (selectedKit is not null && positionalIds.Count == 0)
                {
                    var kitResult = await service.InstallKitAsync(selectedKit, options, cts.Token).ConfigureAwait(false);
                    results = kitResult.Results;
                }
                else
                {
                    results = await service.InstallItemsAsync(selectedItems, options, cts.Token).ConfigureAwait(false);
                }
            }
            finally
            {
                Console.CancelKeyPress -= cancelHandler;
            }

            return ReportInstallResults(results, selectedItems.Count, dryRun);
        }
        finally
        {
            logHandle?.Dispose();
        }
    }

    private static int ReportInstallResults(
        IReadOnlyList<InstallResult> results,
        int totalSelected,
        bool dryRun)
    {
        Console.WriteLine();
        foreach (var result in results)
        {
            var tag = result.Outcome switch
            {
                OperationOutcome.Succeeded => "OK",
                OperationOutcome.Failed => "FALHA",
                OperationOutcome.Skipped => dryRun ? "SIMULAÇÃO" : "PULADO",
                OperationOutcome.Cancelled => "CANCELADO",
                _ => result.Outcome.ToString().ToUpperInvariant(),
            };
            Console.WriteLine($"[{tag}] {result.Item.Name} ({result.Item.Id}): {result.Detail}");
        }

        var succeeded = results.Count(static result => result.Outcome == OperationOutcome.Succeeded);
        var simulated = results.Count(static result => result.Outcome == OperationOutcome.Skipped);
        var failed = results.Count(static result =>
            result.Outcome is OperationOutcome.Failed or OperationOutcome.Cancelled);
        var notExecuted = Math.Max(0, totalSelected - results.Count);

        Console.WriteLine(
            string.Create(
                CultureInfo.InvariantCulture,
                $"Resumo: {succeeded} concluído(s), {simulated} simulado(s), " +
                $"{failed} com falha/cancelado(s), {notExecuted} não executado(s) de {totalSelected}."));

        return failed > 0 ? 1 : 0;
    }

    private static bool ConfirmInstall(InstallConfirmation confirmation, bool assumeYes)
    {
        if (assumeYes)
        {
            return true;
        }

        if (confirmation.Kind == PackageManagerKind.DirectDownload)
        {
            Console.WriteLine();
            Console.WriteLine("O TechKit precisa baixar e executar um instalador:");
            Console.WriteLine($"  Software : {confirmation.Item.Name} ({confirmation.Item.Id})");
            Console.WriteLine($"  URL      : {confirmation.Url}");
            Console.WriteLine($"  SHA-256  : {confirmation.Sha256 ?? "(não informado; será exigida assinatura válida)"}");
            Console.WriteLine("  Origem   : URL direta do catálogo (o arquivo será verificado antes de executar)");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine($"Abrir o site oficial de {confirmation.Item.Name}?");
            Console.WriteLine($"  URL: {confirmation.Url}");
        }

        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Confirmação necessária: execute em terminal interativo ou use --yes.");
            return false;
        }

        Console.Write("Continuar? [s/N] ");
        var answer = Console.ReadLine();
        return answer is not null
            && (answer.Equals("s", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("sim", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("y", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("yes", StringComparison.OrdinalIgnoreCase));
    }

    private static (IOperationLog Log, IDisposable? Handle) OpenOperationLog()
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var logDirectory = Path.Combine(localAppData, "TechKit", "logs");
        var logPath = Path.Combine(logDirectory, "operations.jsonl");

        try
        {
            var fileLog = new JsonLinesOperationLog(logPath);
            return (fileLog, fileLog);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.Error.WriteLine($"Aviso: não foi possível gravar o log em '{logPath}': {ex.Message}");
            return (new InMemoryOperationLog(), null);
        }
    }

    private static string RequireOptionValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length)
        {
            throw new CliUsageException($"{option} requer um valor.");
        }

        return args[++index];
    }

    private static PackageManagerKind? ParseManager(string value) =>
        value.ToLowerInvariant() switch
        {
            "auto" => null,
            "winget" => PackageManagerKind.Winget,
            "choco" or "chocolatey" => PackageManagerKind.Chocolatey,
            "download" or "direct" => PackageManagerKind.DirectDownload,
            "site" or "oficial" => PackageManagerKind.OfficialSite,
            _ => throw new CliUsageException(
                $"Gerenciador inválido: '{value}'. Use auto, winget, choco, download ou site."),
        };

    private sealed class ConsoleProgress : IProgress<InstallProgress>
    {
        private readonly bool _quiet;

        public ConsoleProgress(bool quiet)
        {
            _quiet = quiet;
        }

        public void Report(InstallProgress value)
        {
            if (_quiet)
            {
                return;
            }

            if (value.Phase is InstallPhase.Resolving or InstallPhase.Completed or InstallPhase.Failed)
            {
                return;
            }

            Console.WriteLine($"  [{value.ItemId}] {value.Message}");
        }
    }
}
