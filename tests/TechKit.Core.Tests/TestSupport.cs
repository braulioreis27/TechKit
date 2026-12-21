using System.Net;
using TechKit.Core.Abstractions;
using TechKit.Core.Catalog;
using TechKit.Core.Downloads;
using TechKit.Core.Installation;
using TechKit.Core.Kits;
using TechKit.Core.Logging;
using TechKit.Core.Security;

namespace TechKit.Core.Tests;

internal sealed class FakeProcessRunner : IProcessRunner
{
    public List<ProcessRequest> Requests { get; } = [];

    public Func<ProcessRequest, CancellationToken, Task<ProcessResult>> Handler { get; set; } =
        static (_, _) => Task.FromResult(new ProcessResult(0, string.Empty, string.Empty));

    public Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        Requests.Add(request);
        return Handler(request, cancellationToken);
    }
}

internal sealed class FakeSystemEnvironment : ISystemEnvironment
{
    public bool IsWindows { get; set; } = true;

    public bool IsAdministrator { get; set; } = true;

    public string TemporaryDirectory { get; set; } = Path.Combine(Path.GetTempPath(), "techkit-tests-" + Guid.NewGuid().ToString("N"));

    public HashSet<string> Executables { get; } = new(StringComparer.OrdinalIgnoreCase);

    public List<string> OpenedUrls { get; } = [];

    public Exception? OpenUrlException { get; set; }

    public string? FindExecutable(string fileName) =>
        Executables.Contains(fileName) ? "C:\\fake\\" + fileName + ".exe" : null;

    public void OpenUrl(string url)
    {
        if (OpenUrlException is not null)
        {
            throw OpenUrlException;
        }

        OpenedUrls.Add(url);
    }
}

internal sealed class FakeSignatureVerifier : ISignatureVerifier
{
    public SignatureVerification Result { get; set; } = new(SignatureStatus.Valid);

    public List<string> VerifiedPaths { get; } = [];

    public Task<SignatureVerification> VerifyAsync(string filePath, CancellationToken cancellationToken = default)
    {
        VerifiedPaths.Add(filePath);
        return Task.FromResult(Result);
    }
}

internal sealed class StubHttpHandler : HttpMessageHandler
{
    public Func<HttpRequestMessage, HttpResponseMessage> Handler { get; set; } =
        static _ => new HttpResponseMessage(HttpStatusCode.OK);

    public List<Uri> RequestedUris { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        RequestedUris.Add(request.RequestUri!);
        return Task.FromResult(Handler(request));
    }
}

internal sealed class InlineProgress<T> : IProgress<T>
{
    private readonly Action<T> _handler;

    public InlineProgress(Action<T> handler)
    {
        _handler = handler;
    }

    public void Report(T value) => _handler(value);
}

internal sealed class TempDirectory : IDisposable
{
    public TempDirectory()
    {
        Path = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "techkit-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(Path);
    }

    public string Path { get; }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(Path))
            {
                Directory.Delete(Path, recursive: true);
            }
        }
        catch (IOException)
        {
            // Limpeza best-effort.
        }
    }
}

internal static class TestCatalog
{
    public static CatalogItem Item(
        string id = "sample",
        string name = "Sample App",
        string? winget = null,
        string? choco = null,
        string? download = null,
        IReadOnlyList<string>? downloadArgs = null,
        string? sha256 = null,
        bool requiresAdmin = false) =>
        new()
        {
            Id = id,
            Name = name,
            Homepage = "https://example.com/" + id,
            Winget = winget,
            Choco = choco,
            Download = download,
            DownloadArgs = downloadArgs,
            Sha256 = sha256,
            RequiresAdmin = requiresAdmin,
        };

    public static CatalogData Single(CatalogItem item, KitDefinition? kit = null, IReadOnlyList<RetiredSoftware>? retired = null)
    {
        var category = new CatalogCategory
        {
            Id = "cat",
            Name = "Categoria",
            Items = [item],
        };
        return new CatalogData([category], kit is null ? [] : [kit], retired ?? []);
    }

    public static InstallationService CreateInstallationService(
        CatalogData catalog,
        FakeSystemEnvironment environment,
        FakeProcessRunner processRunner,
        StubHttpHandler httpHandler,
        FakeSignatureVerifier signatureVerifier,
        IOperationLog log,
        HttpClient? httpClient = null)
    {
        var client = httpClient ?? new HttpClient(httpHandler, disposeHandler: false);
        var downloader = new SafeDownloader(client);
        return new InstallationService(catalog, environment, processRunner, downloader, signatureVerifier, log);
    }
}
