using System.Security.Cryptography;

namespace TechKit.Core.Downloads;

/// <summary>Falha em um download seguro (URL inválida, host não permitido, HTTP, limite, hash ou timeout).</summary>
public sealed class DownloadException : Exception
{
    public DownloadException(string message)
        : base(message)
    {
    }

    public DownloadException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>Resultado de um download verificado.</summary>
public sealed record DownloadResult(string FilePath, long BytesWritten, string Sha256);

/// <summary>
/// Download seguro de instaladores: somente HTTPS, hosts da allowlist, redirecionamentos
/// revalidados, limite de tamanho, timeout, arquivo <c>.part</c> + rename e SHA-256 incremental.
/// </summary>
public sealed class SafeDownloader
{
    /// <summary>Limite padrão de 2 GiB por instalador.</summary>
    public const long DefaultMaxBytes = 2L * 1024 * 1024 * 1024;

    /// <summary>Timeout padrão de 15 minutos por download.</summary>
    public static readonly TimeSpan DefaultTimeout = TimeSpan.FromMinutes(15);

    private const int MaxRedirects = 5;
    private const int BufferSize = 81_920;

    private readonly HttpClient _httpClient;

    public SafeDownloader(HttpClient httpClient)
    {
        ArgumentNullException.ThrowIfNull(httpClient);
        _httpClient = httpClient;
    }

    /// <summary>Cria o <see cref="HttpClient"/> padrão com redirecionamentos manuais (para revalidar o host).</summary>
    public static HttpClient CreateHttpClient()
    {
        var handler = new SocketsHttpHandler
        {
            AllowAutoRedirect = false,
            ConnectTimeout = TimeSpan.FromSeconds(20),
            AutomaticDecompression = System.Net.DecompressionMethods.None,
            PooledConnectionLifetime = TimeSpan.FromMinutes(2),
        };

        var client = new HttpClient(handler)
        {
            Timeout = Timeout.InfiniteTimeSpan,
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("TechKit/0.2");
        return client;
    }

    /// <summary>Baixa um arquivo com validação de protocolo, host, tamanho, hash e timeout.</summary>
    public async Task<DownloadResult> DownloadAsync(
        string url,
        string destinationPath,
        string? expectedSha256,
        IReadOnlySet<string> allowedHosts,
        long maxBytes = DefaultMaxBytes,
        TimeSpan? timeout = null,
        IProgress<long>? progress = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(allowedHosts);

        if (string.IsNullOrWhiteSpace(destinationPath))
        {
            throw new ArgumentException("Caminho de destino obrigatório.", nameof(destinationPath));
        }

        if (maxBytes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxBytes), "Limite de tamanho deve ser positivo.");
        }

        var currentUri = ValidateAllowedUri(url, allowedHosts, "URL de download");
        var fullDestination = Path.GetFullPath(destinationPath);
        var partPath = fullDestination + ".part";

        var directory = Path.GetDirectoryName(fullDestination);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var timeoutCts = new CancellationTokenSource(timeout ?? DefaultTimeout);
        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        try
        {
            using var response = await SendFollowingSafeRedirectsAsync(currentUri, allowedHosts, linkedCts.Token)
                .ConfigureAwait(false);

            if (response.Content.Headers.ContentLength is { } contentLength && contentLength > maxBytes)
            {
                throw new DownloadException(
                    $"Arquivo grande demais ({contentLength} bytes; limite {maxBytes} bytes).");
            }

            using var incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            long totalBytes = 0;

            await using var source = await response.Content
                .ReadAsStreamAsync(linkedCts.Token)
                .ConfigureAwait(false);
            await using var destination = new FileStream(
                partPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                BufferSize,
                useAsync: true);

            var buffer = new byte[BufferSize];
            int read;
            while ((read = await source.ReadAsync(buffer, linkedCts.Token).ConfigureAwait(false)) > 0)
            {
                totalBytes += read;
                if (totalBytes > maxBytes)
                {
                    throw new DownloadException($"Download excedeu o limite de {maxBytes} bytes.");
                }

                incrementalHash.AppendData(buffer, 0, read);
                await destination.WriteAsync(buffer.AsMemory(0, read), linkedCts.Token).ConfigureAwait(false);
                progress?.Report(totalBytes);
            }

            await destination.FlushAsync(linkedCts.Token).ConfigureAwait(false);

            var sha256 = Convert.ToHexStringLower(incrementalHash.GetHashAndReset());

            if (!string.IsNullOrWhiteSpace(expectedSha256)
                && !string.Equals(sha256, expectedSha256.Trim(), StringComparison.OrdinalIgnoreCase))
            {
                throw new DownloadException(
                    $"SHA-256 divergente. Esperado: {expectedSha256}; obtido: {sha256}.");
            }

            File.Move(partPath, fullDestination, overwrite: true);
            return new DownloadResult(fullDestination, totalBytes, sha256);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            TryDelete(partPath);
            throw new DownloadException("Tempo limite excedido durante o download.");
        }
        catch (OperationCanceledException)
        {
            TryDelete(partPath);
            throw;
        }
        catch (HttpRequestException ex)
        {
            TryDelete(partPath);
            throw new DownloadException($"Falha de rede no download: {ex.Message}", ex);
        }
        catch (IOException ex)
        {
            TryDelete(partPath);
            throw new DownloadException($"Falha de disco ao salvar o download: {ex.Message}", ex);
        }
        catch (DownloadException)
        {
            TryDelete(partPath);
            throw;
        }
    }

    private async Task<HttpResponseMessage> SendFollowingSafeRedirectsAsync(
        Uri initialUri,
        IReadOnlySet<string> allowedHosts,
        CancellationToken cancellationToken)
    {
        var currentUri = initialUri;
        for (var redirects = 0; redirects <= MaxRedirects; redirects++)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, currentUri);
            var response = await _httpClient
                .SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
                .ConfigureAwait(false);

            var status = (int)response.StatusCode;
            if (status is 301 or 302 or 303 or 307 or 308)
            {
                var location = response.Headers.Location;
                response.Dispose();

                if (location is null)
                {
                    throw new DownloadException($"Redirecionamento HTTP {status} sem cabeçalho Location.");
                }

                var nextUri = location.IsAbsoluteUri ? location : new Uri(currentUri, location);
                currentUri = ValidateAllowedUri(nextUri.AbsoluteUri, allowedHosts, "redirecionamento");
                continue;
            }

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                response.Dispose();
                throw new DownloadException($"Servidor respondeu HTTP {status} para {currentUri}.");
            }

            return response;
        }

        throw new DownloadException($"Redirecionamentos demais (máximo {MaxRedirects}).");
    }

    private static Uri ValidateAllowedUri(string url, IReadOnlySet<string> allowedHosts, string context)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)
            || !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrWhiteSpace(uri.Host))
        {
            throw new DownloadException($"{context} inválida (somente https): '{url}'.");
        }

        if (!allowedHosts.Contains(uri.Host))
        {
            throw new DownloadException($"{context} em host não permitido: '{uri.Host}'.");
        }

        return uri;
    }

    private static void TryDelete(string path)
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
            // Limpeza best-effort do arquivo parcial.
        }
        catch (UnauthorizedAccessException)
        {
            // Sem permissão para remover; o erro original segue propagando.
        }
    }
}
