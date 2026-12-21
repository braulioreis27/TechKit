using System.ComponentModel;
using System.Diagnostics;

namespace TechKit.Core.Abstractions;

/// <summary>Implementação real de <see cref="IProcessRunner"/> usando <see cref="Process"/>.</summary>
public sealed class ProcessRunner : IProcessRunner
{
    public async Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentException.ThrowIfNullOrWhiteSpace(request.FileName);

        var startInfo = new ProcessStartInfo
        {
            FileName = request.FileName,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };

        // ArgumentList evita injeção de comandos e problemas de quoting no Windows.
        foreach (var argument in request.Arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        if (request.Environment is not null)
        {
            foreach (var (key, value) in request.Environment)
            {
                startInfo.Environment[key] = value;
            }
        }

        using var process = new Process { StartInfo = startInfo };

        try
        {
            if (!process.Start())
            {
                return new ProcessResult(1, string.Empty, $"Não foi possível iniciar '{request.FileName}'.");
            }
        }
        catch (Win32Exception ex)
        {
            return new ProcessResult(127, string.Empty, $"Executável não encontrado: {request.FileName} ({ex.Message})");
        }

        using var timeoutCts = new CancellationTokenSource();
        if (request.Timeout is { } timeout)
        {
            timeoutCts.CancelAfter(timeout);
        }

        using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeoutCts.Token);

        var stdoutTask = process.StandardOutput.ReadToEndAsync(linkedCts.Token);
        var stderrTask = process.StandardError.ReadToEndAsync(linkedCts.Token);

        try
        {
            await process.WaitForExitAsync(linkedCts.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            TryKill(process);
            return new ProcessResult(124, string.Empty, $"Tempo limite excedido ao executar '{request.FileName}'.");
        }
        catch (OperationCanceledException)
        {
            TryKill(process);
            throw;
        }

        var stdout = await stdoutTask.ConfigureAwait(false);
        var stderr = await stderrTask.ConfigureAwait(false);
        return new ProcessResult(process.ExitCode, stdout, stderr);
    }

    private static void TryKill(Process process)
    {
        try
        {
            if (!process.HasExited)
            {
                process.Kill(entireProcessTree: true);
            }
        }
        catch (InvalidOperationException)
        {
            // Processo já terminou entre a verificação e o kill.
        }
        catch (Win32Exception)
        {
            // Sem permissão para encerrar; o cancelamento segue propagando.
        }
    }
}
