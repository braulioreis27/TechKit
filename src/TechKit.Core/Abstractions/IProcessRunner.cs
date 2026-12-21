namespace TechKit.Core.Abstractions;

/// <summary>Resultado da execução de um processo externo.</summary>
/// <param name="ExitCode">Código de saída do processo (127 quando o executável não foi encontrado).</param>
/// <param name="StandardOutput">Saída padrão capturada.</param>
/// <param name="StandardError">Saída de erro capturada.</param>
public sealed record ProcessResult(int ExitCode, string StandardOutput, string StandardError)
{
    /// <summary>Indica sucesso (código de saída zero).</summary>
    public bool Succeeded => ExitCode == 0;

    /// <summary>Melhor mensagem disponível para exibir ao usuário.</summary>
    public string ErrorMessage =>
        !string.IsNullOrWhiteSpace(StandardError) ? StandardError.Trim() : StandardOutput.Trim();
}

/// <summary>Descrição de um processo a executar, sempre com argumentos separados (sem shell).</summary>
public sealed record ProcessRequest(
    string FileName,
    IReadOnlyList<string> Arguments,
    TimeSpan? Timeout = null,
    IReadOnlyDictionary<string, string>? Environment = null);

/// <summary>Executa processos externos (winget, choco, instaladores, PowerShell).</summary>
public interface IProcessRunner
{
    Task<ProcessResult> RunAsync(ProcessRequest request, CancellationToken cancellationToken = default);
}
