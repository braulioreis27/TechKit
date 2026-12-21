using System.Net;
using System.Security.Cryptography;
using System.Text;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Installation;
using TechKit.Core.Kits;
using TechKit.Core.Logging;
using TechKit.Core.Packages;
using TechKit.Core.Security;

namespace TechKit.Core.Tests;

public sealed class InstallationServiceTests
{
    [Fact]
    public async Task InstallsWithWingetAndLogsSuccess()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", name: "App", winget: "Vendor.App", choco: "app");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("winget");
        fixture.Runner.Handler = static (_, _) => Task.FromResult(new ProcessResult(0, "Instalado", string.Empty));

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.True(result.Succeeded);
        Assert.Equal(PackageManagerKind.Winget, result.Plan!.Kind);
        var request = Assert.Single(fixture.Runner.Requests);
        Assert.Equal("C:\\fake\\winget.exe", request.FileName);
        Assert.Contains("Vendor.App", request.Arguments);
        var entry = Assert.Single(fixture.Log.Entries);
        Assert.Equal("install", entry.Operation);
        Assert.Equal("app", entry.Target);
        Assert.Equal(OperationOutcome.Succeeded, entry.Outcome);
        Assert.Equal(0, entry.ExitCode);
    }

    [Fact]
    public async Task ReportsFailureWhenManagerExitsNonZero()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", winget: "Vendor.App", choco: "app");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("choco");
        fixture.Runner.Handler = static (_, _) => Task.FromResult(new ProcessResult(5, string.Empty, "erro do choco"));

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.False(result.Succeeded);
        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Equal(5, result.ExitCode);
        Assert.Contains("erro do choco", result.Detail, StringComparison.Ordinal);
        var request = Assert.Single(fixture.Runner.Requests);
        Assert.Equal("C:\\fake\\choco.exe", request.FileName);
        Assert.Equal(["install", "app", "--yes", "--no-progress"], request.Arguments);
        Assert.Equal(OperationOutcome.Failed, Assert.Single(fixture.Log.Entries).Outcome);
    }

    [Fact]
    public async Task DryRunDoesNotExecuteAnything()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", winget: "Vendor.App");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("winget");

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions { DryRun = true });

        Assert.Equal(OperationOutcome.Skipped, result.Outcome);
        Assert.Contains("Simulação: winget install --id=Vendor.App -e", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.Runner.Requests);
        Assert.Empty(fixture.Environment.OpenedUrls);
        Assert.Equal(OperationOutcome.Skipped, Assert.Single(fixture.Log.Entries).Outcome);
    }

    [Fact]
    public async Task BlocksInstallationThatRequiresAdminWhenNotElevated()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", winget: "Vendor.App", requiresAdmin: true);
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("winget");
        fixture.Environment.IsAdministrator = false;

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Contains("administrativos", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.Runner.Requests);
    }

    [Fact]
    public async Task OpensOfficialSiteWhenNoPackageManagerIsAvailable()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "site", name: "Site");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.True(result.Succeeded);
        Assert.Equal(PackageManagerKind.OfficialSite, result.Plan!.Kind);
        Assert.Equal([item.Homepage], fixture.Environment.OpenedUrls);
        Assert.Empty(fixture.Runner.Requests);
    }

    [Fact]
    public async Task OfficialSiteHonorsConfirmationCallback()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "site", name: "Site");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        var options = new InstallOptions
        {
            ConfirmAsync = static (_, _) => Task.FromResult(false),
        };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.Equal(OperationOutcome.Cancelled, result.Outcome);
        Assert.Empty(fixture.Environment.OpenedUrls);
    }

    [Fact]
    public async Task OfficialSiteOpenFailureReturnsFailed()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "site", name: "Site");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.OpenUrlException = new InvalidOperationException("sem navegador");

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Contains("sem navegador", result.Detail, StringComparison.Ordinal);
    }

    [Fact]
    public async Task DirectDownloadConfirmsDownloadsVerifiesAndRunsInstaller()
    {
        using var temp = new TempDirectory();
        var content = Encoding.UTF8.GetBytes("instalador-falso");
        var sha = Convert.ToHexStringLower(SHA256.HashData(content));
        var item = TestCatalog.Item(
            id: "direct",
            name: "Direct App",
            download: "https://files.example.com/setup.exe",
            downloadArgs: ["/S"],
            sha256: sha);
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.HttpHandler.Handler = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(content),
        };
        InstallConfirmation? confirmation = null;
        byte[]? installerBytes = null;
        string? installerPath = null;
        fixture.Runner.Handler = (request, _) =>
        {
            installerPath = request.FileName;
            installerBytes = File.ReadAllBytes(request.FileName);
            return Task.FromResult(new ProcessResult(0, string.Empty, string.Empty));
        };
        var options = new InstallOptions
        {
            ConfirmAsync = (value, _) =>
            {
                confirmation = value;
                return Task.FromResult(true);
            },
        };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.True(result.Succeeded);
        Assert.Equal(PackageManagerKind.DirectDownload, result.Plan!.Kind);
        Assert.NotNull(confirmation);
        Assert.Equal("https://files.example.com/setup.exe", confirmation!.Url);
        Assert.Equal(sha, confirmation.Sha256);
        Assert.Equal(content, installerBytes);
        Assert.NotNull(installerPath);
        Assert.EndsWith("direct-setup.exe", installerPath, StringComparison.Ordinal);
        var request = Assert.Single(fixture.Runner.Requests);
        Assert.Equal(["/S"], request.Arguments);
        Assert.Equal([installerPath], fixture.Signatures.VerifiedPaths);
        Assert.False(File.Exists(installerPath));
        Assert.True(result.Detail.Contains("SHA-256 e assinatura Authenticode verificados", StringComparison.Ordinal));
    }

    [Fact]
    public async Task DirectDownloadIsNeverExecutedWithoutConfirmation()
    {
        using var temp = new TempDirectory();
        var content = Encoding.UTF8.GetBytes("instalador");
        var item = TestCatalog.Item(
            id: "direct",
            download: "https://files.example.com/setup.exe",
            sha256: Convert.ToHexStringLower(SHA256.HashData(content)));
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.HttpHandler.Handler = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(content),
        };

        var result = await fixture.Service.InstallItemAsync(item, new InstallOptions());

        Assert.Equal(OperationOutcome.Cancelled, result.Outcome);
        Assert.Contains("não confirmado", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.HttpHandler.RequestedUris);
        Assert.Empty(fixture.Runner.Requests);
    }

    [Fact]
    public async Task DirectDownloadRejectsUnsignedFileWithoutHash()
    {
        using var temp = new TempDirectory();
        var content = Encoding.UTF8.GetBytes("instalador");
        var item = TestCatalog.Item(id: "direct", download: "https://files.example.com/setup.exe");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.HttpHandler.Handler = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(content),
        };
        fixture.Signatures.Result = new SignatureVerification(SignatureStatus.NotSigned);
        var options = new InstallOptions { ConfirmAsync = static (_, _) => Task.FromResult(true) };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Contains("sem assinatura válida", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.Runner.Requests);
        var downloads = Path.Combine(fixture.Environment.TemporaryDirectory, "downloads");
        Assert.True(!Directory.Exists(downloads) || Directory.GetFiles(downloads).Length == 0);
    }

    [Fact]
    public async Task DirectDownloadRejectsInvalidSignatureEvenWithMatchingHash()
    {
        using var temp = new TempDirectory();
        var content = Encoding.UTF8.GetBytes("instalador");
        var item = TestCatalog.Item(
            id: "direct",
            download: "https://files.example.com/setup.exe",
            sha256: Convert.ToHexStringLower(SHA256.HashData(content)));
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.HttpHandler.Handler = _ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(content),
        };
        fixture.Signatures.Result = new SignatureVerification(SignatureStatus.Invalid, "HashMismatch");
        var options = new InstallOptions { ConfirmAsync = static (_, _) => Task.FromResult(true) };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Contains("Assinatura do instalador inválida", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.Runner.Requests);
    }

    [Fact]
    public async Task DirectDownloadFailureReturnsFailedWithoutRunningInstaller()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(
            id: "direct",
            download: "https://files.example.com/setup.exe",
            sha256: new string('a', 64));
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.HttpHandler.Handler = _ => new HttpResponseMessage(HttpStatusCode.InternalServerError);
        var options = new InstallOptions { ConfirmAsync = static (_, _) => Task.FromResult(true) };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.Equal(OperationOutcome.Failed, result.Outcome);
        Assert.Contains("Falha no download", result.Detail, StringComparison.Ordinal);
        Assert.Empty(fixture.Runner.Requests);
        Assert.Equal(OperationOutcome.Failed, Assert.Single(fixture.Log.Entries).Outcome);
    }

    [Fact]
    public async Task KitStopsAtFirstFailureByDefault()
    {
        using var temp = new TempDirectory();
        var items = new[]
        {
            TestCatalog.Item(id: "a", winget: "A.App"),
            TestCatalog.Item(id: "b", winget: "B.App"),
            TestCatalog.Item(id: "c", winget: "C.App"),
        };
        var catalog = CatalogWith(items);
        using var fixture = CreateFixture(catalog, temp);
        fixture.Environment.Executables.Add("winget");
        fixture.Runner.Handler = static (request, _) =>
            request.Arguments.Contains("B.App")
                ? Task.FromResult(new ProcessResult(1, string.Empty, "falhou"))
                : Task.FromResult(new ProcessResult(0, string.Empty, string.Empty));
        var kit = new KitDefinition { Id = "kit", Name = "Kit", Items = ["a", "b", "c"] };

        var result = await fixture.Service.InstallKitAsync(kit, new InstallOptions());

        Assert.True(result.HasFailures);
        Assert.False(result.Succeeded);
        Assert.Equal(["a", "b"], result.Results.Select(static item => item.Item.Id));
        Assert.Equal(2, fixture.Runner.Requests.Count);
        Assert.Equal(2, fixture.Log.Entries.Count);
    }

    [Fact]
    public async Task KitContinuesAfterFailureWhenRequested()
    {
        using var temp = new TempDirectory();
        var items = new[]
        {
            TestCatalog.Item(id: "a", winget: "A.App"),
            TestCatalog.Item(id: "b", winget: "B.App"),
            TestCatalog.Item(id: "c", winget: "C.App"),
        };
        var catalog = CatalogWith(items);
        using var fixture = CreateFixture(catalog, temp);
        fixture.Environment.Executables.Add("winget");
        fixture.Runner.Handler = static (request, _) =>
            request.Arguments.Contains("B.App")
                ? Task.FromResult(new ProcessResult(1, string.Empty, "falhou"))
                : Task.FromResult(new ProcessResult(0, string.Empty, string.Empty));
        var kit = new KitDefinition { Id = "kit", Name = "Kit", Items = ["a", "b", "c"] };

        var result = await fixture.Service.InstallKitAsync(kit, new InstallOptions { ContinueOnError = true });

        Assert.True(result.HasFailures);
        Assert.Equal(3, result.Results.Count);
        Assert.Equal(OperationOutcome.Failed, result.Results[1].Outcome);
        Assert.Equal(OperationOutcome.Succeeded, result.Results[2].Outcome);
        Assert.Equal(3, fixture.Runner.Requests.Count);
    }

    [Fact]
    public async Task KitSucceedsWhenAllItemsSucceed()
    {
        using var temp = new TempDirectory();
        var items = new[]
        {
            TestCatalog.Item(id: "a", winget: "A.App"),
            TestCatalog.Item(id: "b", winget: "B.App"),
        };
        using var fixture = CreateFixture(CatalogWith(items), temp);
        fixture.Environment.Executables.Add("winget");
        var kit = new KitDefinition { Id = "kit", Name = "Kit", Items = ["a", "b"] };

        var result = await fixture.Service.InstallKitAsync(kit, new InstallOptions());

        Assert.True(result.Succeeded);
        Assert.Equal(2, result.Results.Count);
        Assert.Equal(2, fixture.Log.Entries.Count);
    }

    [Fact]
    public async Task KitReportsMissingItemAsFailureInsteadOfThrowing()
    {
        using var temp = new TempDirectory();
        var items = new[]
        {
            TestCatalog.Item(id: "a", winget: "A.App"),
            TestCatalog.Item(id: "b", winget: "B.App"),
        };
        using var fixture = CreateFixture(CatalogWith(items), temp);
        fixture.Environment.Executables.Add("winget");
        var kit = new KitDefinition { Id = "kit", Name = "Kit", Items = ["a", "inexistente", "b"] };

        var result = await fixture.Service.InstallKitAsync(kit, new InstallOptions());

        Assert.True(result.HasFailures);
        Assert.False(result.Succeeded);
        Assert.Equal(2, result.Results.Count);
        var missing = result.Results[1];
        Assert.Equal("inexistente", missing.Item.Id);
        Assert.Equal(OperationOutcome.Failed, missing.Outcome);
        Assert.Contains("não encontrado no catálogo", missing.Detail, StringComparison.Ordinal);
        Assert.Single(fixture.Runner.Requests);
        Assert.Equal(2, fixture.Log.Entries.Count);
        Assert.Equal(OperationOutcome.Failed, fixture.Log.Entries[1].Outcome);
    }

    [Fact]
    public async Task KitContinuesAfterMissingItemWhenRequested()
    {
        using var temp = new TempDirectory();
        var items = new[]
        {
            TestCatalog.Item(id: "a", winget: "A.App"),
            TestCatalog.Item(id: "b", winget: "B.App"),
        };
        using var fixture = CreateFixture(CatalogWith(items), temp);
        fixture.Environment.Executables.Add("winget");
        var kit = new KitDefinition { Id = "kit", Name = "Kit", Items = ["inexistente", "a", "b"] };

        var result = await fixture.Service.InstallKitAsync(kit, new InstallOptions { ContinueOnError = true });

        Assert.Equal(3, result.Results.Count);
        Assert.Equal(OperationOutcome.Failed, result.Results[0].Outcome);
        Assert.Equal(OperationOutcome.Succeeded, result.Results[1].Outcome);
        Assert.Equal(OperationOutcome.Succeeded, result.Results[2].Outcome);
        Assert.Equal(2, fixture.Runner.Requests.Count);
    }

    [Fact]
    public async Task ReportsProgressPhases()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", winget: "Vendor.App");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("winget");
        var phases = new List<InstallPhase>();
        var options = new InstallOptions { Progress = new InlineProgress<InstallProgress>(p => phases.Add(p.Phase)) };

        var result = await fixture.Service.InstallItemAsync(item, options);

        Assert.True(result.Succeeded);
        Assert.Contains(InstallPhase.Resolving, phases);
        Assert.Contains(InstallPhase.Running, phases);
        Assert.Contains(InstallPhase.Completed, phases);
    }

    [Fact]
    public async Task CancellationIsLoggedAndPropagated()
    {
        using var temp = new TempDirectory();
        var item = TestCatalog.Item(id: "app", winget: "Vendor.App");
        using var fixture = CreateFixture(TestCatalog.Single(item), temp);
        fixture.Environment.Executables.Add("winget");
        fixture.Runner.Handler = static (_, cancellationToken) =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new ProcessResult(0, string.Empty, string.Empty));
        };
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => fixture.Service.InstallItemAsync(item, new InstallOptions(), cts.Token));

        var entry = Assert.Single(fixture.Log.Entries);
        Assert.Equal(OperationOutcome.Cancelled, entry.Outcome);
    }

    private static CatalogData CatalogWith(params CatalogItem[] items) =>
        new(
            [new CatalogCategory { Id = "cat", Name = "Categoria", Items = items }],
            [],
            []);

    private static Fixture CreateFixture(CatalogData catalog, TempDirectory temp)
    {
        var environment = new FakeSystemEnvironment
        {
            IsWindows = true,
            IsAdministrator = true,
            TemporaryDirectory = Path.Combine(temp.Path, "techkit-temp"),
        };
        var runner = new FakeProcessRunner();
        var httpHandler = new StubHttpHandler();
        var signatures = new FakeSignatureVerifier();
        var log = new InMemoryOperationLog();
        var client = new HttpClient(httpHandler, disposeHandler: false);
        var service = TestCatalog.CreateInstallationService(
            catalog, environment, runner, httpHandler, signatures, log, client);
        return new Fixture(service, environment, runner, httpHandler, signatures, log, client);
    }

    private sealed record Fixture(
        InstallationService Service,
        FakeSystemEnvironment Environment,
        FakeProcessRunner Runner,
        StubHttpHandler HttpHandler,
        FakeSignatureVerifier Signatures,
        InMemoryOperationLog Log,
        HttpClient Client) : IDisposable
    {
        public void Dispose() => Client.Dispose();
    }
}
