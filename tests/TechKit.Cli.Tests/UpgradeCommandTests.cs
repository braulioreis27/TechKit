using System.Globalization;
using System.Reflection;
using System.Text.Json;
using TechKit.Core.Abstractions;
using TechKit.Core.Logging;
using TechKit.Core.Updates;

namespace TechKit.Cli.Tests;

public sealed class UpgradeCommandTests
{
    private static readonly SoftwareUpdate Firefox = new(
        "Mozilla Firefox", "Mozilla.Firefox", "120.0", "121.0", "winget");

    [Fact]
    public async Task CheckListsUpdatesAndLogsSuccess()
    {
        var (exitCode, output, error, log, service, _) = await RunAsync(
            [],
            setup: static service => service.Updates.Add(Firefox));

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Contains("1 atualização(ões) disponível(is):", output, StringComparison.Ordinal);
        Assert.Contains("Mozilla.Firefox", output, StringComparison.Ordinal);
        Assert.Contains("120.0 -> 121.0", output, StringComparison.Ordinal);
        Assert.Equal(1, service.CheckCalls);
        var entry = Assert.Single(log.Entries);
        Assert.Equal("updates-check", entry.Operation);
        Assert.Equal(OperationOutcome.Succeeded, entry.Outcome);
    }

    [Fact]
    public async Task CheckWithoutUpdatesReportsNone()
    {
        var (exitCode, output, _, log, service, _) = await RunAsync([]);

        Assert.Equal(0, exitCode);
        Assert.Contains("Nenhuma atualização disponível.", output, StringComparison.Ordinal);
        Assert.Equal(1, service.CheckCalls);
        Assert.Equal(OperationOutcome.Succeeded, Assert.Single(log.Entries).Outcome);
    }

    [Fact]
    public async Task CheckWithJsonSerializesUpdates()
    {
        var (exitCode, output, _, _, _, _) = await RunAsync(
            ["--json"],
            setup: static service => service.Updates.Add(Firefox));

        Assert.Equal(0, exitCode);
        using var document = JsonDocument.Parse(output);
        var update = Assert.Single(document.RootElement.EnumerateArray());
        Assert.Equal("Mozilla.Firefox", update.GetProperty("PackageId").GetString());
        Assert.Equal("121.0", update.GetProperty("AvailableVersion").GetString());
    }

    [Fact]
    public async Task CheckFailureReportsErrorAndLogsFailure()
    {
        var (exitCode, output, error, log, _, _) = await RunAsync(
            [],
            setup: static service => service.CheckException = new InvalidOperationException("winget indisponível"));

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.Contains("winget indisponível", error, StringComparison.Ordinal);
        var entry = Assert.Single(log.Entries);
        Assert.Equal(OperationOutcome.Failed, entry.Outcome);
        Assert.Equal("updates-check", entry.Operation);
    }

    [Fact]
    public async Task UpgradeAllAsksConfirmationAndStopsWhenDenied()
    {
        var prompts = new List<string>();
        var (exitCode, output, _, log, service, _) = await RunAsync(
            ["--all"],
            confirm: prompt =>
            {
                prompts.Add(prompt);
                return false;
            });

        Assert.Equal(1, exitCode);
        Assert.Contains("cancelada", output, StringComparison.Ordinal);
        Assert.Equal(0, service.UpgradeAllCalls);
        Assert.Empty(log.Entries);
        var prompt = Assert.Single(prompts);
        Assert.Contains("winget upgrade --all", prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UpgradeAllAppliesWhenConfirmed()
    {
        var (exitCode, output, error, log, service, _) = await RunAsync(
            ["--all"],
            confirm: static _ => true);

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Contains("Pacotes atualizados via winget.", output, StringComparison.Ordinal);
        Assert.Equal(1, service.UpgradeAllCalls);
        var entry = Assert.Single(log.Entries);
        Assert.Equal("upgrade-all", entry.Operation);
        Assert.Equal("winget", entry.Target);
        Assert.Equal(OperationOutcome.Succeeded, entry.Outcome);
    }

    [Fact]
    public async Task UpgradeAllWithYesSkipsConfirmation()
    {
        var (exitCode, _, _, _, service, _) = await RunAsync(
            ["--all", "--yes"],
            confirm: static _ => throw new InvalidOperationException("não deveria perguntar"));

        Assert.Equal(0, exitCode);
        Assert.Equal(1, service.UpgradeAllCalls);
    }

    [Fact]
    public async Task UpgradeAllFailureReportsErrorAndLogsFailure()
    {
        var (exitCode, output, error, log, _, _) = await RunAsync(
            ["--all", "-y"],
            setup: static service => service.UpgradeAllResult = new ProcessResult(1, string.Empty, "sem rede"));

        Assert.Equal(1, exitCode);
        Assert.Empty(output);
        Assert.Contains("Falha ao atualizar (código 1): sem rede", error, StringComparison.Ordinal);
        var entry = Assert.Single(log.Entries);
        Assert.Equal(OperationOutcome.Failed, entry.Outcome);
        Assert.Equal(1, entry.ExitCode);
    }

    [Fact]
    public async Task UpgradePackageByIdAppliesAndLogs()
    {
        var (exitCode, output, error, log, service, _) = await RunAsync(
            ["--id", "Mozilla.Firefox", "--yes"]);

        Assert.Equal(0, exitCode);
        Assert.Empty(error);
        Assert.Contains("Mozilla.Firefox", output, StringComparison.Ordinal);
        Assert.Equal(["Mozilla.Firefox"], service.UpgradedPackages);
        var entry = Assert.Single(log.Entries);
        Assert.Equal("upgrade-package", entry.Operation);
        Assert.Equal("Mozilla.Firefox", entry.Target);
        Assert.Equal(OperationOutcome.Succeeded, entry.Outcome);
    }

    [Fact]
    public async Task UpgradePackageAcceptsPositionalIdAndInlineOption()
    {
        var (exitCode, _, _, _, service, _) = await RunAsync(["Mozilla.Firefox", "-y"]);
        Assert.Equal(0, exitCode);
        Assert.Equal(["Mozilla.Firefox"], service.UpgradedPackages);

        var (inlineExit, _, _, _, inlineService, _) = await RunAsync(["--id=Mozilla.Firefox", "--yes"]);
        Assert.Equal(0, inlineExit);
        Assert.Equal(["Mozilla.Firefox"], inlineService.UpgradedPackages);
    }

    [Fact]
    public async Task UpgradePackageAsksConfirmationAndStopsWhenDenied()
    {
        var (exitCode, output, _, _, service, _) = await RunAsync(
            ["Mozilla.Firefox"],
            confirm: static _ => false);

        Assert.Equal(1, exitCode);
        Assert.Contains("cancelada", output, StringComparison.Ordinal);
        Assert.Empty(service.UpgradedPackages);
    }

    [Fact]
    public async Task UpgradePackageFailureReportsErrorAndLogsFailure()
    {
        var (exitCode, _, error, log, _, _) = await RunAsync(
            ["--id", "Mozilla.Firefox", "--yes"],
            setup: static service => service.UpgradePackageResult = new ProcessResult(2, string.Empty, "pacote não encontrado"));

        Assert.Equal(1, exitCode);
        Assert.Contains("pacote não encontrado", error, StringComparison.Ordinal);
        var entry = Assert.Single(log.Entries);
        Assert.Equal(OperationOutcome.Failed, entry.Outcome);
        Assert.Equal("upgrade-package", entry.Operation);
    }

    private static readonly string[] AllAndPackage = ["--all", "Mozilla.Firefox"];
    private static readonly string[] AllAndId = ["--all", "--id", "Mozilla.Firefox"];
    private static readonly string[] TwoPositional = ["a", "b"];
    private static readonly string[] IdAndPositional = ["--id", "a", "b"];
    private static readonly string[] JsonAndAll = ["--json", "--all"];
    private static readonly string[] JsonAndPackage = ["--json", "Mozilla.Firefox"];
    private static readonly string[] UnknownOption = ["--desconhecida"];
    private static readonly string[] MissingIdValue = ["--id"];
    private static readonly string[] EmptyId = ["--id="];

    public static TheoryData<string[]> InvalidArguments => new()
    {
        AllAndPackage,
        AllAndId,
        TwoPositional,
        IdAndPositional,
        JsonAndAll,
        JsonAndPackage,
        UnknownOption,
        MissingIdValue,
        EmptyId,
    };

    [Theory]
    [MemberData(nameof(InvalidArguments))]
    public async Task InvalidArgumentsThrowUsageException(string[] args)
    {
        await Assert.ThrowsAsync<CliUsageException>(() => RunAsync(args));
    }

    [Fact]
    public void CliVersionComesFromAssemblyInformationalVersion()
    {
        var informational = typeof(UpgradeCommand).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        var expected = informational?.Split('+')[0];

        Assert.False(string.IsNullOrWhiteSpace(expected));
        Assert.Equal(expected, Program.CliVersion);
        Assert.Matches(@"^\d+\.\d+\.\d+", Program.CliVersion);
    }

    private static async Task<(int ExitCode, string Output, string Error, InMemoryOperationLog Log, FakeUpdateService Service, List<string> Prompts)>
        RunAsync(
            string[] args,
            Action<FakeUpdateService>? setup = null,
            Func<string, bool>? confirm = null)
    {
        var service = new FakeUpdateService();
        setup?.Invoke(service);
        var log = new InMemoryOperationLog();
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);
        var prompts = new List<string>();

        var exitCode = await UpgradeCommand.ExecuteAsync(
            args,
            service,
            log,
            output,
            error,
            prompt =>
            {
                prompts.Add(prompt);
                return confirm is null || confirm(prompt);
            });

        return (exitCode, output.ToString(), error.ToString(), log, service, prompts);
    }
}
