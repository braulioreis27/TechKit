using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using TechKit.Core.Abstractions;
using TechKit.Core.Logging;
using TechKit.Core.Updates;

namespace TechKit.Cli;

internal static partial class Program
{
    private static async Task<int> RunUpgradeAsync(string[] args)
    {
        var (log, logHandle) = OpenOperationLog();
        using var cts = new CancellationTokenSource();
        ConsoleCancelEventHandler cancelHandler = (_, eventArgs) =>
        {
            eventArgs.Cancel = true;
            cts.Cancel();
        };
        Console.CancelKeyPress += cancelHandler;

        try
        {
            var service = new WingetUpdateService(new ProcessRunner(), new SystemEnvironment());
            return await UpgradeCommand
                .ExecuteAsync(args, service, log, Console.Out, Console.Error, ConfirmUpgrade, cts.Token)
                .ConfigureAwait(false);
        }
        finally
        {
            Console.CancelKeyPress -= cancelHandler;
            logHandle?.Dispose();
        }
    }

    private static bool ConfirmUpgrade(string prompt)
    {
        if (Console.IsInputRedirected)
        {
            Console.Error.WriteLine("Confirmação necessária: execute em terminal interativo ou use --yes.");
            return false;
        }

        Console.Write(prompt);
        var answer = Console.ReadLine();
        return answer is not null
            && (answer.Equals("s", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("sim", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("y", StringComparison.OrdinalIgnoreCase)
                || answer.Equals("yes", StringComparison.OrdinalIgnoreCase));
    }
}

/// <summary>Implementação testável dos comandos <c>upgrade</c>/<c>update</c>.</summary>
internal static class UpgradeCommand
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static async Task<int> ExecuteAsync(
        string[] args,
        IUpdateService updateService,
        IOperationLog? log,
        TextWriter output,
        TextWriter error,
        Func<string, bool> confirm,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(updateService);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);
        ArgumentNullException.ThrowIfNull(confirm);

        var all = false;
        var json = false;
        var assumeYes = false;
        string? packageId = null;
        var positional = new List<string>();

        for (var i = 0; i < args.Length; i++)
        {
            var arg = args[i];
            switch (arg)
            {
                case "--all":
                    all = true;
                    break;

                case "--json":
                    json = true;
                    break;

                case "--yes":
                case "-y":
                    assumeYes = true;
                    break;

                case "--id":
                    packageId = RequireValue(args, ref i, "--id");
                    break;

                default:
                    if (arg.StartsWith("--id=", StringComparison.Ordinal))
                    {
                        packageId = arg["--id=".Length..];
                    }
                    else if (arg.StartsWith('-'))
                    {
                        throw new CliUsageException($"Opção desconhecida para upgrade: '{arg}'.");
                    }
                    else
                    {
                        positional.Add(arg);
                    }

                    break;
            }
        }

        if (positional.Count > 1)
        {
            throw new CliUsageException("upgrade aceita no máximo um id de pacote.");
        }

        if (packageId is not null && positional.Count == 1)
        {
            throw new CliUsageException("Informe o pacote apenas uma vez (posicional ou --id).");
        }

        packageId ??= positional.Count == 1 ? positional[0] : null;
        if (packageId is not null && string.IsNullOrWhiteSpace(packageId))
        {
            throw new CliUsageException("Informe um id de pacote válido para upgrade.");
        }

        if (all && packageId is not null)
        {
            throw new CliUsageException("Use --all ou um pacote específico, não ambos.");
        }

        if (json && (all || packageId is not null))
        {
            throw new CliUsageException("--json só pode ser usado na verificação (sem --all nem pacote).");
        }

        if (all)
        {
            return await UpgradeAllAsync(updateService, log, output, error, confirm, assumeYes, cancellationToken)
                .ConfigureAwait(false);
        }

        if (packageId is not null)
        {
            return await UpgradePackageAsync(
                    updateService, log, output, error, confirm, packageId, assumeYes, cancellationToken)
                .ConfigureAwait(false);
        }

        return await CheckAsync(updateService, log, output, error, json, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<int> CheckAsync(
        IUpdateService updateService,
        IOperationLog? log,
        TextWriter output,
        TextWriter error,
        bool json,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();
        IReadOnlyList<SoftwareUpdate> updates;
        try
        {
            updates = await updateService.CheckUpdatesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException ex)
        {
            stopwatch.Stop();
            error.WriteLine(ex.Message);
            Record(log, "updates-check", "winget", OperationOutcome.Failed, null, stopwatch.Elapsed, ex.Message);
            return 1;
        }

        stopwatch.Stop();
        if (json)
        {
            output.WriteLine(JsonSerializer.Serialize(updates, JsonOptions));
        }
        else if (updates.Count == 0)
        {
            output.WriteLine("Nenhuma atualização disponível.");
        }
        else
        {
            output.WriteLine(
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"{updates.Count} atualização(ões) disponível(is):"));
            foreach (var update in updates)
            {
                output.WriteLine(
                    $"  {update.Name} ({update.PackageId}): {update.CurrentVersion} -> {update.AvailableVersion} [{update.Source}]");
            }
        }

        Record(
            log,
            "updates-check",
            "winget",
            OperationOutcome.Succeeded,
            0,
            stopwatch.Elapsed,
            string.Create(
                CultureInfo.InvariantCulture,
                $"Verificação concluída: {updates.Count} atualização(ões)."));
        return 0;
    }

    private static async Task<int> UpgradeAllAsync(
        IUpdateService updateService,
        IOperationLog? log,
        TextWriter output,
        TextWriter error,
        Func<string, bool> confirm,
        bool assumeYes,
        CancellationToken cancellationToken)
    {
        if (!assumeYes
            && !confirm("Executar 'winget upgrade --all' agora? Isso atualiza todos os pacotes reconhecidos pelo winget. [s/N] "))
        {
            output.WriteLine("Atualização em massa cancelada.");
            return 1;
        }

        var stopwatch = Stopwatch.StartNew();
        var result = await updateService.UpgradeAllAsync(cancellationToken).ConfigureAwait(false);
        stopwatch.Stop();

        if (result.Succeeded)
        {
            const string detail = "winget upgrade --all concluído.";
            output.WriteLine("Pacotes atualizados via winget.");
            Record(log, "upgrade-all", "winget", OperationOutcome.Succeeded, result.ExitCode, stopwatch.Elapsed, detail);
            return 0;
        }

        var message = FormatFailure(result);
        error.WriteLine(message);
        Record(log, "upgrade-all", "winget", OperationOutcome.Failed, result.ExitCode, stopwatch.Elapsed, message);
        return 1;
    }

    private static async Task<int> UpgradePackageAsync(
        IUpdateService updateService,
        IOperationLog? log,
        TextWriter output,
        TextWriter error,
        Func<string, bool> confirm,
        string packageId,
        bool assumeYes,
        CancellationToken cancellationToken)
    {
        if (!assumeYes && !confirm($"Atualizar o pacote '{packageId}' via winget? [s/N] "))
        {
            output.WriteLine("Atualização cancelada.");
            return 1;
        }

        var stopwatch = Stopwatch.StartNew();
        var result = await updateService.UpgradePackageAsync(packageId, cancellationToken).ConfigureAwait(false);
        stopwatch.Stop();

        if (result.Succeeded)
        {
            var detail = $"Pacote '{packageId}' atualizado via winget.";
            output.WriteLine(detail);
            Record(
                log, "upgrade-package", packageId, OperationOutcome.Succeeded, result.ExitCode, stopwatch.Elapsed, detail);
            return 0;
        }

        var message = FormatFailure(result);
        error.WriteLine(message);
        Record(
            log, "upgrade-package", packageId, OperationOutcome.Failed, result.ExitCode, stopwatch.Elapsed, message);
        return 1;
    }

    private static string FormatFailure(ProcessResult result)
    {
        var detail = string.IsNullOrWhiteSpace(result.ErrorMessage)
            ? string.Create(CultureInfo.InvariantCulture, $"Falha no winget (código {result.ExitCode}).")
            : result.ErrorMessage;
        return $"Falha ao atualizar (código {result.ExitCode}): {detail}";
    }

    private static void Record(
        IOperationLog? log,
        string operation,
        string target,
        OperationOutcome outcome,
        int? exitCode,
        TimeSpan duration,
        string detail) =>
        log?.Record(new OperationLogEntry(DateTimeOffset.UtcNow, operation, target, outcome, exitCode, duration, detail));

    private static string RequireValue(string[] args, ref int index, string option)
    {
        if (index + 1 >= args.Length)
        {
            throw new CliUsageException($"{option} requer um valor.");
        }

        return args[++index];
    }
}
