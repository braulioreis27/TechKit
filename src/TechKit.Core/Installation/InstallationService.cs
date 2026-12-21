using System.Diagnostics;
using System.Globalization;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Downloads;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Security;
using TechKit.Core.Kits;

namespace TechKit.Core.Installation;

/// <summary>Dados exibidos ao usuário antes de baixar um instalador ou abrir o site oficial.</summary>
public sealed record InstallConfirmation(
    PackageManagerKind Kind,
    CatalogItem Item,
    string? Url,
    string? Sha256);

/// <summary>Fases reportadas durante a instalação (para UI/CLI).</summary>
public enum InstallPhase
{
    Resolving,
    AwaitingConfirmation,
    Downloading,
    Verifying,
    Running,
    OpeningSite,
    Completed,
    Failed,
}

/// <summary>Evento de progresso de instalação.</summary>
public sealed record InstallProgress(string ItemId, InstallPhase Phase, string Message);

/// <summary>Opções de instalação compartilhadas entre item único, kit e CLI/UI.</summary>
public sealed class InstallOptions
{
    /// <summary>Quando verdadeiro, apenas resolve e descreve o plano, sem executar nada.</summary>
    public bool DryRun { get; init; }

    /// <summary>Estratégia forçada; nulo usa a prioridade padrão winget → choco → download → site.</summary>
    public PackageManagerKind? ForcedManager { get; init; }

    /// <summary>Em kits, continua nos itens seguintes após uma falha.</summary>
    public bool ContinueOnError { get; init; }

    /// <summary>
    /// Confirmação explícita do usuário para download direto e (quando fornecida) para abrir o site.
    /// Obrigatória para download; sem ela o download não é executado.
    /// </summary>
    public Func<InstallConfirmation, CancellationToken, Task<bool>>? ConfirmAsync { get; init; }

    /// <summary>Recebe atualizações de progresso.</summary>
    public IProgress<InstallProgress>? Progress { get; init; }
}

/// <summary>Resultado da instalação de um item.</summary>
public sealed record InstallResult(
    CatalogItem Item,
    InstallPlan? Plan,
    OperationOutcome Outcome,
    int? ExitCode,
    string Detail)
{
    public bool Succeeded => Outcome == OperationOutcome.Succeeded;
}

/// <summary>Resultado da instalação de um kit (sequência de itens).</summary>
public sealed record KitInstallResult(string KitId, IReadOnlyList<InstallResult> Results)
{
    public bool HasFailures => Results.Any(static result => result.Outcome is OperationOutcome.Failed or OperationOutcome.Cancelled);

    public bool Succeeded => !HasFailures && Results.Count > 0;
}

/// <summary>
/// Orquestra a instalação de itens e kits: resolve estratégia, executa winget/Chocolatey,
/// baixa e verifica instaladores diretos e faz fallback para o site oficial, registrando logs.
/// </summary>
public sealed class InstallationService : IInstallationService
{
    private const int MaxDetailLength = 500;
    private static readonly TimeSpan InstallerTimeout = TimeSpan.FromMinutes(30);

    private readonly CatalogData _catalog;
    private readonly ISystemEnvironment _environment;
    private readonly IProcessRunner _processRunner;
    private readonly SafeDownloader _downloader;
    private readonly ISignatureVerifier _signatureVerifier;
    private readonly IOperationLog _log;
    private readonly InstallStrategyResolver _resolver;

    public InstallationService(
        CatalogData catalog,
        ISystemEnvironment environment,
        IProcessRunner processRunner,
        SafeDownloader downloader,
        ISignatureVerifier signatureVerifier,
        IOperationLog log,
        InstallStrategyResolver? resolver = null)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(environment);
        ArgumentNullException.ThrowIfNull(processRunner);
        ArgumentNullException.ThrowIfNull(downloader);
        ArgumentNullException.ThrowIfNull(signatureVerifier);
        ArgumentNullException.ThrowIfNull(log);

        _catalog = catalog;
        _environment = environment;
        _processRunner = processRunner;
        _downloader = downloader;
        _signatureVerifier = signatureVerifier;
        _log = log;
        _resolver = resolver ?? new InstallStrategyResolver();
    }

    /// <summary>Instala um item do catálogo seguindo as opções informadas.</summary>
    public async Task<InstallResult> InstallItemAsync(
        CatalogItem item,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(options);

        var stopwatch = Stopwatch.StartNew();
        Report(options, item.Id, InstallPhase.Resolving, $"Resolvendo estratégia para {item.Name}...");

        InstallPlan plan;
        try
        {
            var availability = PackageManagerAvailability.FromEnvironment(_environment);
            plan = _resolver.Resolve(item, availability, options.ForcedManager);
        }
        catch (InstallPlanningException ex)
        {
            return Complete(item, null, OperationOutcome.Failed, null, ex.Message, stopwatch, options);
        }

        if (options.DryRun)
        {
            var detail = $"Simulação: {plan.Describe()}";
            return Complete(item, plan, OperationOutcome.Skipped, null, detail, stopwatch, options);
        }

        try
        {
            return plan.Kind switch
            {
                PackageManagerKind.Winget => await InstallWithManagerAsync(
                    item, plan, "winget", options, stopwatch, cancellationToken).ConfigureAwait(false),
                PackageManagerKind.Chocolatey => await InstallWithManagerAsync(
                    item, plan, "choco", options, stopwatch, cancellationToken).ConfigureAwait(false),
                PackageManagerKind.DirectDownload => await InstallDirectDownloadAsync(
                    item, plan, options, stopwatch, cancellationToken).ConfigureAwait(false),
                PackageManagerKind.OfficialSite => await OpenOfficialSiteAsync(
                    item, plan, options, stopwatch, cancellationToken).ConfigureAwait(false),
                _ => Complete(
                    item, plan, OperationOutcome.Failed, null, $"Estratégia não suportada: {plan.Kind}.", stopwatch, options),
            };
        }
        catch (OperationCanceledException)
        {
            Record(item.Id, OperationOutcome.Cancelled, null, stopwatch, "Cancelado pelo usuário.");
            Report(options, item.Id, InstallPhase.Failed, "Operação cancelada.");
            throw;
        }
    }

    /// <summary>Instala todos os itens de um kit na ordem definida, parando na primeira falha por padrão.</summary>
    public async Task<KitInstallResult> InstallKitAsync(
        KitDefinition kit,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(kit);
        ArgumentNullException.ThrowIfNull(options);

        var results = new List<InstallResult>(kit.Items.Count);
        foreach (var itemId in kit.Items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!_catalog.TryGetItem(itemId, out var item))
            {
                // Item ausente é reportado como falha explícita (sem exceção), mantendo a
                // contagem de resultados alinhada com a definição do kit.
                var missing = new CatalogItem { Id = itemId, Name = itemId, Homepage = string.Empty };
                var failed = Complete(
                    missing,
                    null,
                    OperationOutcome.Failed,
                    null,
                    $"Item do kit não encontrado no catálogo: '{itemId}'.",
                    Stopwatch.StartNew(),
                    options);
                results.Add(failed);
                if (!options.ContinueOnError)
                {
                    break;
                }

                continue;
            }

            var result = await InstallItemAsync(item, options, cancellationToken).ConfigureAwait(false);
            results.Add(result);

            var shouldStop = (result.Outcome is OperationOutcome.Failed or OperationOutcome.Cancelled)
                && !options.ContinueOnError;
            if (shouldStop)
            {
                break;
            }
        }

        return new KitInstallResult(kit.Id, results);
    }

    /// <summary>Instala uma lista de itens em sequência (usada pela CLI para vários IDs).</summary>
    public async Task<IReadOnlyList<InstallResult>> InstallItemsAsync(
        IEnumerable<CatalogItem> items,
        InstallOptions options,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(options);

        var results = new List<InstallResult>();
        foreach (var item in items)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var result = await InstallItemAsync(item, options, cancellationToken).ConfigureAwait(false);
            results.Add(result);

            var shouldStop = (result.Outcome is OperationOutcome.Failed or OperationOutcome.Cancelled)
                && !options.ContinueOnError;
            if (shouldStop)
            {
                break;
            }
        }

        return results;
    }

    private async Task<InstallResult> InstallWithManagerAsync(
        CatalogItem item,
        InstallPlan plan,
        string executableName,
        InstallOptions options,
        Stopwatch stopwatch,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plan.PackageId);

        if (item.RequiresAdmin && !_environment.IsAdministrator)
        {
            return Complete(
                item, plan, OperationOutcome.Failed, null,
                "Este item requer privilégios administrativos. Execute o TechKit como administrador.",
                stopwatch, options);
        }

        var executablePath = _environment.FindExecutable(executableName) ?? executableName;
        var baseRequest = plan.Kind == PackageManagerKind.Winget
            ? PackageManagerCommands.BuildWingetInstall(plan.PackageId)
            : PackageManagerCommands.BuildChocolateyInstall(plan.PackageId);
        var request = baseRequest with { FileName = executablePath };

        Report(options, item.Id, InstallPhase.Running, $"Executando {executableName} para {item.Name}...");
        var result = await _processRunner.RunAsync(request, cancellationToken).ConfigureAwait(false);

        if (result.Succeeded)
        {
            return Complete(
                item, plan, OperationOutcome.Succeeded, result.ExitCode,
                "Instalado com sucesso.", stopwatch, options);
        }

        return Complete(
            item, plan, OperationOutcome.Failed, result.ExitCode,
            Truncate(result.ErrorMessage), stopwatch, options);
    }

    private async Task<InstallResult> InstallDirectDownloadAsync(
        CatalogItem item,
        InstallPlan plan,
        InstallOptions options,
        Stopwatch stopwatch,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(plan.DownloadUrl);

        if (item.RequiresAdmin && !_environment.IsAdministrator)
        {
            return Complete(
                item, plan, OperationOutcome.Failed, null,
                "Este item requer privilégios administrativos. Execute o TechKit como administrador.",
                stopwatch, options);
        }

        // Sem confirmação explícita nunca baixamos nem executamos um instalador.
        var confirmation = new InstallConfirmation(plan.Kind, item, plan.DownloadUrl, plan.Sha256);
        Report(options, item.Id, InstallPhase.AwaitingConfirmation, "Aguardando confirmação para baixar o instalador...");
        var confirmed = options.ConfirmAsync is not null
            && await options.ConfirmAsync(confirmation, cancellationToken).ConfigureAwait(false);
        if (!confirmed)
        {
            return Complete(
                item, plan, OperationOutcome.Cancelled, null,
                "Download não confirmado pelo usuário.", stopwatch, options);
        }

        var downloadPath = BuildDownloadPath(item, plan.DownloadUrl);
        var allowedHosts = GetAllowedHosts(item);
        DownloadResult download;
        try
        {
            Report(options, item.Id, InstallPhase.Downloading, $"Baixando {plan.DownloadUrl}...");
            download = await _downloader
                .DownloadAsync(
                    plan.DownloadUrl,
                    downloadPath,
                    plan.Sha256,
                    allowedHosts,
                    cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        catch (DownloadException ex)
        {
            return Complete(
                item, plan, OperationOutcome.Failed, null,
                Truncate($"Falha no download: {ex.Message}"), stopwatch, options);
        }

        try
        {
            Report(options, item.Id, InstallPhase.Verifying, "Verificando integridade do instalador...");
            var verification = await VerifyDownloadedFileAsync(download, plan, cancellationToken).ConfigureAwait(false);
            if (!verification.Accepted)
            {
                return Complete(
                    item, plan, OperationOutcome.Failed, null,
                    Truncate(verification.Detail), stopwatch, options);
            }

            Report(options, item.Id, InstallPhase.Running, $"Executando instalador de {item.Name}...");
            var request = new ProcessRequest(
                download.FilePath,
                plan.DownloadArgs ?? [],
                InstallerTimeout);
            var result = await _processRunner.RunAsync(request, cancellationToken).ConfigureAwait(false);

            var detail = result.Succeeded
                ? $"Instalado com sucesso. {verification.Detail}"
                : Truncate(result.ErrorMessage);
            return Complete(
                item,
                plan,
                result.Succeeded ? OperationOutcome.Succeeded : OperationOutcome.Failed,
                result.ExitCode,
                detail,
                stopwatch,
                options);
        }
        finally
        {
            TryDeleteFile(download.FilePath);
        }
    }

    private async Task<(bool Accepted, string Detail)> VerifyDownloadedFileAsync(
        DownloadResult download,
        InstallPlan plan,
        CancellationToken cancellationToken)
    {
        var hasHash = !string.IsNullOrWhiteSpace(plan.Sha256);
        var signature = await _signatureVerifier
            .VerifyAsync(download.FilePath, cancellationToken)
            .ConfigureAwait(false);

        if (signature.Status == SignatureStatus.Invalid)
        {
            return (false, $"Assinatura do instalador inválida: {signature.Detail ?? "sem detalhe"}");
        }

        if (!hasHash && !signature.IsValid)
        {
            return (false,
                $"Instalador sem SHA-256 no catálogo e sem assinatura válida ({signature.Status}). Download descartado.");
        }

        var detail = signature.IsValid
            ? "SHA-256 e assinatura Authenticode verificados."
            : "SHA-256 verificado.";
        return (true, detail);
    }

    private async Task<InstallResult> OpenOfficialSiteAsync(
        CatalogItem item,
        InstallPlan plan,
        InstallOptions options,
        Stopwatch stopwatch,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(plan.DownloadUrl))
        {
            return Complete(
                item, plan, OperationOutcome.Failed, null, "Item sem homepage oficial.", stopwatch, options);
        }

        if (options.ConfirmAsync is not null)
        {
            Report(options, item.Id, InstallPhase.AwaitingConfirmation, "Aguardando confirmação para abrir o site oficial...");
            var confirmation = new InstallConfirmation(plan.Kind, item, plan.DownloadUrl, null);
            var confirmed = await options.ConfirmAsync(confirmation, cancellationToken).ConfigureAwait(false);
            if (!confirmed)
            {
                return Complete(
                    item, plan, OperationOutcome.Cancelled, null,
                    "Abertura do site não confirmada pelo usuário.", stopwatch, options);
            }
        }

        try
        {
            Report(options, item.Id, InstallPhase.OpeningSite, $"Abrindo {plan.DownloadUrl}...");
            _environment.OpenUrl(plan.DownloadUrl);
            return Complete(
                item, plan, OperationOutcome.Succeeded, null,
                $"Site oficial aberto no navegador: {plan.DownloadUrl}", stopwatch, options);
        }
        catch (InvalidOperationException ex)
        {
            return Complete(
                item, plan, OperationOutcome.Failed, null, Truncate(ex.Message), stopwatch, options);
        }
    }

    private InstallResult Complete(
        CatalogItem item,
        InstallPlan? plan,
        OperationOutcome outcome,
        int? exitCode,
        string detail,
        Stopwatch stopwatch,
        InstallOptions options)
    {
        stopwatch.Stop();
        Record(item.Id, outcome, exitCode, stopwatch, detail);
        Report(
            options,
            item.Id,
            outcome is OperationOutcome.Succeeded or OperationOutcome.Skipped
                ? InstallPhase.Completed
                : InstallPhase.Failed,
            detail);
        return new InstallResult(item, plan, outcome, exitCode, detail);
    }

    private void Record(string itemId, OperationOutcome outcome, int? exitCode, Stopwatch stopwatch, string detail)
    {
        _log.Record(
            new OperationLogEntry(
                DateTimeOffset.UtcNow,
                Operation: "install",
                Target: itemId,
                Outcome: outcome,
                ExitCode: exitCode,
                Duration: stopwatch.Elapsed,
                Detail: detail));
    }

    private static void Report(InstallOptions options, string itemId, InstallPhase phase, string message) =>
        options.Progress?.Report(new InstallProgress(itemId, phase, message));

    private string BuildDownloadPath(CatalogItem item, string url)
    {
        var fromUrl = Uri.TryCreate(url, UriKind.Absolute, out var uri)
            ? SanitizeFileName(uri.Segments.LastOrDefault() ?? string.Empty)
            : string.Empty;

        var fileName = !string.IsNullOrWhiteSpace(fromUrl)
            ? $"{item.Id}-{fromUrl}"
            : $"{item.Id}.exe";

        return Path.Combine(_environment.TemporaryDirectory, "downloads", fileName);
    }

    private static string SanitizeFileName(string value)
    {
        var cleaned = value.Trim().TrimEnd('/');
        var queryIndex = cleaned.IndexOf('?', StringComparison.Ordinal);
        if (queryIndex >= 0)
        {
            cleaned = cleaned[..queryIndex];
        }

        var invalid = Path.GetInvalidFileNameChars();
        var chars = cleaned.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray();
        return new string(chars);
    }

    private static HashSet<string> GetAllowedHosts(CatalogItem item)
    {
        var hosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (Uri.TryCreate(item.Homepage, UriKind.Absolute, out var homepage))
        {
            hosts.Add(homepage.Host);
        }

        if (!string.IsNullOrWhiteSpace(item.Download)
            && Uri.TryCreate(item.Download, UriKind.Absolute, out var download))
        {
            hosts.Add(download.Host);
        }

        return hosts;
    }

    private static string Truncate(string value) =>
        value.Length <= MaxDetailLength
            ? value
            : string.Create(CultureInfo.InvariantCulture, $"{value[..MaxDetailLength]}...");

    private static void TryDeleteFile(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
            // Limpeza best-effort do instalador temporário.
        }
        catch (UnauthorizedAccessException)
        {
            // Sem permissão para remover; o resultado da instalação já foi registrado.
        }
    }
}
