using TechKit.Core.Abstractions;
using TechKit.Core.Security;

namespace TechKit.Core.Tests;

public sealed class SignatureVerifierTests
{
    [Fact]
    public async Task ReturnsUnsupportedOutsideWindows()
    {
        var runner = new FakeProcessRunner();
        var environment = new FakeSystemEnvironment { IsWindows = false };
        var verifier = new PowerShellSignatureVerifier(runner, environment);

        var result = await verifier.VerifyAsync("/tmp/setup.exe");

        Assert.Equal(SignatureStatus.Unsupported, result.Status);
        Assert.Empty(runner.Requests);
    }

    [Fact]
    public async Task ReturnsInvalidWhenFileDoesNotExist()
    {
        var runner = new FakeProcessRunner();
        var environment = new FakeSystemEnvironment { IsWindows = true };
        var verifier = new PowerShellSignatureVerifier(runner, environment);

        var result = await verifier.VerifyAsync(Path.Combine(Path.GetTempPath(), "techkit-missing-" + Guid.NewGuid().ToString("N")));

        Assert.Equal(SignatureStatus.Invalid, result.Status);
        Assert.Empty(runner.Requests);
    }

    [Fact]
    public async Task ReturnsValidWhenPowerShellReportsValid()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "setup.exe");
        await File.WriteAllTextAsync(file, "binario");
        var runner = new FakeProcessRunner
        {
            Handler = static (_, _) => Task.FromResult(new ProcessResult(0, "Valid\r\n", string.Empty)),
        };
        var environment = new FakeSystemEnvironment { IsWindows = true };
        var verifier = new PowerShellSignatureVerifier(runner, environment);

        var result = await verifier.VerifyAsync(file);

        Assert.Equal(SignatureStatus.Valid, result.Status);
        var request = Assert.Single(runner.Requests);
        Assert.Equal("powershell.exe", request.FileName);
        Assert.Contains("-NoProfile", request.Arguments);
        Assert.Contains("-NonInteractive", request.Arguments);
        Assert.NotNull(request.Environment);
        Assert.Equal(file, request.Environment!["TECHKIT_SIGNATURE_FILE"]);
    }

    [Theory]
    [InlineData("NotSigned", SignatureStatus.NotSigned)]
    [InlineData("HashMismatch", SignatureStatus.Invalid)]
    [InlineData("UnknownError", SignatureStatus.Invalid)]
    public async Task MapsPowerShellStatus(string output, SignatureStatus expected)
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "setup.exe");
        await File.WriteAllTextAsync(file, "binario");
        var runner = new FakeProcessRunner
        {
            Handler = (_, _) => Task.FromResult(new ProcessResult(0, output + Environment.NewLine, string.Empty)),
        };
        var verifier = new PowerShellSignatureVerifier(runner, new FakeSystemEnvironment { IsWindows = true });

        var result = await verifier.VerifyAsync(file);

        Assert.Equal(expected, result.Status);
    }

    [Fact]
    public async Task ReturnsInvalidWhenPowerShellFails()
    {
        using var temp = new TempDirectory();
        var file = Path.Combine(temp.Path, "setup.exe");
        await File.WriteAllTextAsync(file, "binario");
        var runner = new FakeProcessRunner
        {
            Handler = static (_, _) => Task.FromResult(new ProcessResult(1, string.Empty, "erro")),
        };
        var verifier = new PowerShellSignatureVerifier(runner, new FakeSystemEnvironment { IsWindows = true });

        var result = await verifier.VerifyAsync(file);

        Assert.Equal(SignatureStatus.Invalid, result.Status);
        Assert.Contains("erro", result.Detail, StringComparison.Ordinal);
    }
}
