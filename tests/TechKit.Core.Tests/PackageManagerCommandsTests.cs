using TechKit.Core.Packages;

namespace TechKit.Core.Tests;

public sealed class PackageManagerCommandsTests
{
    [Fact]
    public void WingetCommandIsNonInteractiveAndSilent()
    {
        var request = PackageManagerCommands.BuildWingetInstall("Microsoft.Teams");

        Assert.Equal("winget", request.FileName);
        Assert.Equal(
            [
                "install",
                "--id",
                "Microsoft.Teams",
                "--exact",
                "--silent",
                "--accept-package-agreements",
                "--accept-source-agreements",
                "--disable-interactivity",
            ],
            request.Arguments);
        Assert.Equal(TimeSpan.FromMinutes(30), request.Timeout);
    }

    [Fact]
    public void ChocolateyCommandIsNonInteractive()
    {
        var request = PackageManagerCommands.BuildChocolateyInstall("googlechrome");

        Assert.Equal("choco", request.FileName);
        Assert.Equal(["install", "googlechrome", "--yes", "--no-progress"], request.Arguments);
    }

    [Fact]
    public void EmptyPackageIdIsRejected()
    {
        Assert.Throws<ArgumentException>(() => PackageManagerCommands.BuildWingetInstall(" "));
        Assert.Throws<ArgumentException>(() => PackageManagerCommands.BuildChocolateyInstall(string.Empty));
    }
}
