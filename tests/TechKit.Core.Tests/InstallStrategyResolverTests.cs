using TechKit.Core.Packages;

namespace TechKit.Core.Tests;

public sealed class InstallStrategyResolverTests
{
    private readonly InstallStrategyResolver _resolver = new();

    [Fact]
    public void PrefersWingetWhenAvailable()
    {
        var item = TestCatalog.Item(winget: "Vendor.App", choco: "app", download: "https://example.com/app.exe");

        var plan = _resolver.Resolve(item, new PackageManagerAvailability(true, true));

        Assert.Equal(PackageManagerKind.Winget, plan.Kind);
        Assert.Equal("Vendor.App", plan.PackageId);
    }

    [Fact]
    public void FallsBackToChocolateyWhenWingetIsUnavailable()
    {
        var item = TestCatalog.Item(winget: "Vendor.App", choco: "app");

        var plan = _resolver.Resolve(item, new PackageManagerAvailability(false, true));

        Assert.Equal(PackageManagerKind.Chocolatey, plan.Kind);
        Assert.Equal("app", plan.PackageId);
    }

    [Fact]
    public void FallsBackToDirectDownloadWhenNoManagerIsAvailable()
    {
        var item = TestCatalog.Item(
            download: "https://example.com/app/setup.exe",
            downloadArgs: ["/S", "/v"],
            sha256: new string('b', 64));

        var plan = _resolver.Resolve(item, new PackageManagerAvailability(false, false));

        Assert.Equal(PackageManagerKind.DirectDownload, plan.Kind);
        Assert.Null(plan.PackageId);
        Assert.Equal("https://example.com/app/setup.exe", plan.DownloadUrl);
        Assert.Equal(["/S", "/v"], plan.DownloadArgs);
        Assert.Equal(new string('b', 64), plan.Sha256);
    }

    [Fact]
    public void FallsBackToOfficialSiteWhenNothingElseExists()
    {
        var item = TestCatalog.Item();

        var plan = _resolver.Resolve(item, new PackageManagerAvailability(false, false));

        Assert.Equal(PackageManagerKind.OfficialSite, plan.Kind);
        Assert.Equal(item.Homepage, plan.DownloadUrl);
    }

    [Fact]
    public void ForcedManagerUsesRequestedStrategy()
    {
        var item = TestCatalog.Item(winget: "Vendor.App", choco: "app");

        var plan = _resolver.Resolve(item, new PackageManagerAvailability(true, true), PackageManagerKind.Chocolatey);

        Assert.Equal(PackageManagerKind.Chocolatey, plan.Kind);
        Assert.Equal("app", plan.PackageId);
    }

    [Fact]
    public void ForcedManagerFailsWhenItemHasNoPackage()
    {
        var item = TestCatalog.Item(choco: null);

        var exception = Assert.Throws<InstallPlanningException>(
            () => _resolver.Resolve(item, new PackageManagerAvailability(true, true), PackageManagerKind.Chocolatey));

        Assert.Contains("Chocolatey", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ForcedManagerFailsWhenManagerIsUnavailable()
    {
        var item = TestCatalog.Item(winget: "Vendor.App");

        var exception = Assert.Throws<InstallPlanningException>(
            () => _resolver.Resolve(item, new PackageManagerAvailability(false, false), PackageManagerKind.Winget));

        Assert.Contains("winget", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ForcedDirectDownloadRequiresCatalogUrl()
    {
        var item = TestCatalog.Item();

        var exception = Assert.Throws<InstallPlanningException>(
            () => _resolver.Resolve(item, new PackageManagerAvailability(false, false), PackageManagerKind.DirectDownload));

        Assert.Contains("download direto", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void PlanDescriptionIncludesCommand()
    {
        var plan = new InstallPlan(PackageManagerKind.Winget, "Vendor.App");

        Assert.Equal("winget install --id=Vendor.App -e", plan.Describe());
    }
}
