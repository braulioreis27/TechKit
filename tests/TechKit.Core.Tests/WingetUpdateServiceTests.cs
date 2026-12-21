using TechKit.Core.Abstractions;
using TechKit.Core.Updates;

namespace TechKit.Core.Tests;

public sealed class WingetUpdateServiceTests
{
    private const string SampleOutput = """
        Name                          Id                        Version      Available    Source
        ----------------------------  ------------------------  -----------  -----------  ------
        Mozilla Firefox               Mozilla.Firefox           120.0        121.0        winget
        Git                           Git.Git                   2.40.0       2.41.0       winget
        2 upgrades available.
        """;

    [Fact]
    public void ParsesUpgradeTable()
    {
        var updates = WingetUpdateService.ParseUpgradeOutput(SampleOutput);

        Assert.Equal(2, updates.Count);
        Assert.Equal(
            new SoftwareUpdate("Mozilla Firefox", "Mozilla.Firefox", "120.0", "121.0", "winget"),
            updates[0]);
        Assert.Equal(
            new SoftwareUpdate("Git", "Git.Git", "2.40.0", "2.41.0", "winget"),
            updates[1]);
    }

    [Fact]
    public void ParsesTableWithAnsiCodesAndProgressLines()
    {
        var noisy = "\u001b[?25lFound Firefox [1/2]\r\u001b[2K" + SampleOutput + "\r\n\u001b[?25h";

        var updates = WingetUpdateService.ParseUpgradeOutput(noisy);

        Assert.Equal(2, updates.Count);
        Assert.Equal("Mozilla.Firefox", updates[0].PackageId);
    }

    [Fact]
    public void ParsesLocalizedHeadersByColumnAlignment()
    {
        var localized = """
            Nome                          Identificador             Versão       Disponível   Origem
            ----------------------------  ------------------------  -----------  -----------  ------
            Mozilla Firefox               Mozilla.Firefox           120.0        121.0        winget
            1 atualização disponível.
            """;

        var updates = WingetUpdateService.ParseUpgradeOutput(localized);

        var update = Assert.Single(updates);
        Assert.Equal("Mozilla Firefox", update.Name);
        Assert.Equal("Mozilla.Firefox", update.PackageId);
    }

    [Fact]
    public void ReturnsEmptyWhenThereAreNoUpdates()
    {
        Assert.Empty(WingetUpdateService.ParseUpgradeOutput(string.Empty));
        Assert.Empty(WingetUpdateService.ParseUpgradeOutput("No installed package found matching input criteria."));
    }

    [Fact]
    public void FallsBackToWhitespaceColumnsWithoutSeparator()
    {
        var output = "Mozilla Firefox   Mozilla.Firefox   120.0   121.0   winget";

        var update = Assert.Single(WingetUpdateService.ParseUpgradeOutput(output));

        Assert.Equal("Mozilla.Firefox", update.PackageId);
        Assert.Equal("121.0", update.AvailableVersion);
    }

    [Fact]
    public void WhitespaceFallbackSkipsLocalizedHeaderAndSummaryLines()
    {
        var output = """
            Nome                          Identificador             Versão       Disponível   Origem
            Mozilla Firefox               Mozilla.Firefox           120.0        121.0        winget
            1 atualização disponível.
            """;

        var update = Assert.Single(WingetUpdateService.ParseUpgradeOutput(output));

        Assert.Equal("Mozilla.Firefox", update.PackageId);
        Assert.Equal("Mozilla Firefox", update.Name);
    }

    [Fact]
    public void WhitespaceFallbackSkipsEnglishHeader()
    {
        var output = """
            Name                          Id                        Version      Available    Source
            Mozilla Firefox               Mozilla.Firefox           120.0        121.0        winget
            """;

        var update = Assert.Single(WingetUpdateService.ParseUpgradeOutput(output));

        Assert.Equal("Mozilla.Firefox", update.PackageId);
    }

    [Fact]
    public async Task CheckUpdatesRunsWingetUpgrade()
    {
        var runner = new FakeProcessRunner
        {
            Handler = static (_, _) => Task.FromResult(new ProcessResult(0, SampleOutput, string.Empty)),
        };
        var environment = new FakeSystemEnvironment();
        environment.Executables.Add("winget");
        var service = new WingetUpdateService(runner, environment);

        var updates = await service.CheckUpdatesAsync();

        Assert.Equal(2, updates.Count);
        var request = Assert.Single(runner.Requests);
        Assert.Equal("C:\\fake\\winget.exe", request.FileName);
        Assert.Equal(
            ["upgrade", "--include-unknown", "--accept-source-agreements", "--disable-interactivity"],
            request.Arguments);
    }

    [Fact]
    public async Task CheckUpdatesFailsWhenWingetIsUnavailable()
    {
        var service = new WingetUpdateService(new FakeProcessRunner(), new FakeSystemEnvironment());

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckUpdatesAsync());

        Assert.Contains("winget não está disponível", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CheckUpdatesFailsOnNonZeroExitCode()
    {
        var runner = new FakeProcessRunner
        {
            Handler = static (_, _) => Task.FromResult(new ProcessResult(5, string.Empty, "erro winget")),
        };
        var environment = new FakeSystemEnvironment();
        environment.Executables.Add("winget");
        var service = new WingetUpdateService(runner, environment);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => service.CheckUpdatesAsync());

        Assert.Contains("código 5", exception.Message, StringComparison.Ordinal);
        Assert.Contains("erro winget", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UpgradeAllBuildsNonInteractiveCommand()
    {
        var runner = new FakeProcessRunner();
        var environment = new FakeSystemEnvironment();
        environment.Executables.Add("winget");
        var service = new WingetUpdateService(runner, environment);

        var result = await service.UpgradeAllAsync();

        Assert.True(result.Succeeded);
        var request = Assert.Single(runner.Requests);
        Assert.Equal(
            [
                "upgrade",
                "--all",
                "--include-unknown",
                "--silent",
                "--accept-package-agreements",
                "--accept-source-agreements",
                "--disable-interactivity",
            ],
            request.Arguments);
    }

    [Fact]
    public async Task UpgradePackageBuildsExactCommand()
    {
        var runner = new FakeProcessRunner();
        var environment = new FakeSystemEnvironment();
        environment.Executables.Add("winget");
        var service = new WingetUpdateService(runner, environment);

        await service.UpgradePackageAsync("Mozilla.Firefox");

        var request = Assert.Single(runner.Requests);
        Assert.Equal(
            [
                "upgrade",
                "--id",
                "Mozilla.Firefox",
                "--exact",
                "--silent",
                "--accept-package-agreements",
                "--accept-source-agreements",
                "--disable-interactivity",
            ],
            request.Arguments);
    }

    [Fact]
    public async Task UpgradePackageRejectsEmptyId()
    {
        var service = new WingetUpdateService(new FakeProcessRunner(), new FakeSystemEnvironment());

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpgradePackageAsync(" "));
    }
}
