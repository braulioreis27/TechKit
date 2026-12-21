using System.Net;
using System.Security.Cryptography;
using System.Text;
using TechKit.Core.Downloads;

namespace TechKit.Core.Tests;

public sealed class SafeDownloaderTests
{
    private static readonly HashSet<string> AllowedHosts =
        new(StringComparer.OrdinalIgnoreCase) { "files.example.com" };

    [Fact]
    public async Task DownloadsFileAndVerifiesSha256()
    {
        var content = Encoding.UTF8.GetBytes("conteudo-do-instalador");
        var expectedSha = Convert.ToHexStringLower(SHA256.HashData(content));
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();
        var destination = Path.Combine(temp.Path, "sub", "setup.exe");
        var progress = new List<long>();

        var result = await downloader.DownloadAsync(
            "https://files.example.com/setup.exe",
            destination,
            expectedSha.ToUpperInvariant(),
            AllowedHosts,
            progress: new InlineProgress<long>(progress.Add));

        Assert.Equal(content, await File.ReadAllBytesAsync(destination));
        Assert.Equal(expectedSha, result.Sha256);
        Assert.Equal(content.Length, result.BytesWritten);
        Assert.Equal(destination, result.FilePath);
        Assert.Equal(content.Length, progress[^1]);
        Assert.False(File.Exists(destination + ".part"));
    }

    [Fact]
    public async Task RejectsSha256MismatchAndCleansUp()
    {
        var content = Encoding.UTF8.GetBytes("conteudo");
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();
        var destination = Path.Combine(temp.Path, "setup.exe");

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/setup.exe",
                destination,
                new string('0', 64),
                AllowedHosts));

        Assert.Contains("SHA-256 divergente", exception.Message, StringComparison.Ordinal);
        Assert.False(File.Exists(destination));
        Assert.False(File.Exists(destination + ".part"));
    }

    [Fact]
    public async Task RejectsNonHttpsUrls()
    {
        var handler = new StubHttpHandler();
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);

        await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync("http://files.example.com/setup.exe", "/tmp/x", null, AllowedHosts));

        Assert.Empty(handler.RequestedUris);
    }

    [Fact]
    public async Task RejectsHostOutsideAllowlist()
    {
        var handler = new StubHttpHandler();
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync("https://evil.example.com/setup.exe", "/tmp/x", null, AllowedHosts));

        Assert.Contains("host não permitido", exception.Message, StringComparison.Ordinal);
        Assert.Empty(handler.RequestedUris);
    }

    [Fact]
    public async Task FollowsRedirectWithinAllowlist()
    {
        var content = Encoding.UTF8.GetBytes("final");
        var handler = new StubHttpHandler
        {
            Handler = request => request.RequestUri!.AbsolutePath == "/start"
                ? new HttpResponseMessage(HttpStatusCode.Redirect)
                {
                    Headers = { Location = new Uri("https://files.example.com/final.exe") },
                }
                : new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();
        var destination = Path.Combine(temp.Path, "setup.exe");

        var result = await downloader.DownloadAsync(
            "https://files.example.com/start",
            destination,
            null,
            AllowedHosts);

        Assert.Equal(content, await File.ReadAllBytesAsync(destination));
        Assert.Equal(2, handler.RequestedUris.Count);
        Assert.Equal(content.Length, result.BytesWritten);
    }

    [Fact]
    public async Task RejectsRedirectToHostOutsideAllowlist()
    {
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.Redirect)
            {
                Headers = { Location = new Uri("https://evil.example.com/payload.exe") },
            },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/start",
                Path.Combine(temp.Path, "setup.exe"),
                null,
                AllowedHosts));

        Assert.Contains("host não permitido", exception.Message, StringComparison.Ordinal);
        Assert.Single(handler.RequestedUris);
    }

    [Fact]
    public async Task RejectsTooManyRedirects()
    {
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.Redirect)
            {
                Headers = { Location = new Uri("https://files.example.com/loop") },
            },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/start",
                Path.Combine(temp.Path, "setup.exe"),
                null,
                AllowedHosts));

        Assert.Contains("Redirecionamentos demais", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task RejectsFileLargerThanLimit()
    {
        var content = new byte[100];
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(content) },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();
        var destination = Path.Combine(temp.Path, "setup.exe");

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/setup.exe",
                destination,
                null,
                AllowedHosts,
                maxBytes: 10));

        Assert.Contains("grande demais", exception.Message, StringComparison.Ordinal);
        Assert.False(File.Exists(destination));
        Assert.False(File.Exists(destination + ".part"));
    }

    [Fact]
    public async Task RejectsHttpErrorStatus()
    {
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.NotFound),
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();

        var exception = await Assert.ThrowsAsync<DownloadException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/setup.exe",
                Path.Combine(temp.Path, "setup.exe"),
                null,
                AllowedHosts));

        Assert.Contains("HTTP 404", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PropagatesCancellation()
    {
        var handler = new StubHttpHandler
        {
            Handler = _ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) },
        };
        using var client = new HttpClient(handler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        using var temp = new TempDirectory();
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => downloader.DownloadAsync(
                "https://files.example.com/setup.exe",
                Path.Combine(temp.Path, "setup.exe"),
                null,
                AllowedHosts,
                cancellationToken: cts.Token));
    }
}
