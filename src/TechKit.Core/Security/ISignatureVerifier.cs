using TechKit.Core.Abstractions;

namespace TechKit.Core.Security;

/// <summary>Resultado da verificação de assinatura Authenticode de um arquivo.</summary>
public enum SignatureStatus
{
    /// <summary>Assinatura presente e válida.</summary>
    Valid,

    /// <summary>Assinatura inválida, corrompida ou não confiável.</summary>
    Invalid,

    /// <summary>Arquivo sem assinatura digital.</summary>
    NotSigned,

    /// <summary>Verificação indisponível na plataforma (ex.: Linux/macOS).</summary>
    Unsupported,
}

/// <summary>Resultado detalhado da verificação de assinatura.</summary>
public sealed record SignatureVerification(SignatureStatus Status, string? Detail = null)
{
    public bool IsValid => Status == SignatureStatus.Valid;
}

/// <summary>Verifica a assinatura Authenticode de um instalador baixado.</summary>
public interface ISignatureVerifier
{
    Task<SignatureVerification> VerifyAsync(string filePath, CancellationToken cancellationToken = default);
}

/// <summary>
/// Verificação Authenticode via <c>Get-AuthenticodeSignature</c> do Windows PowerShell.
/// O caminho do arquivo é passado por variável de ambiente para evitar injeção no comando.
/// </summary>
public sealed class PowerShellSignatureVerifier : ISignatureVerifier
{
    private const string FileEnvironmentVariable = "TECHKIT_SIGNATURE_FILE";
    private const string Script = "(Get-AuthenticodeSignature -LiteralPath $env:TECHKIT_SIGNATURE_FILE).Status";

    private readonly IProcessRunner _processRunner;
    private readonly ISystemEnvironment _environment;

    public PowerShellSignatureVerifier(IProcessRunner processRunner, ISystemEnvironment environment)
    {
        _processRunner = processRunner;
        _environment = environment;
    }

    public async Task<SignatureVerification> VerifyAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        if (!_environment.IsWindows)
        {
            return new SignatureVerification(SignatureStatus.Unsupported, "Assinatura Authenticode só existe no Windows.");
        }

        if (!File.Exists(filePath))
        {
            return new SignatureVerification(SignatureStatus.Invalid, "Arquivo não encontrado para verificação.");
        }

        var request = new ProcessRequest(
            "powershell.exe",
            [
                "-NoProfile",
                "-NonInteractive",
                "-ExecutionPolicy",
                "Bypass",
                "-Command",
                Script,
            ],
            TimeSpan.FromSeconds(60),
            new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [FileEnvironmentVariable] = filePath,
            });

        var result = await _processRunner.RunAsync(request, cancellationToken).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            return new SignatureVerification(
                SignatureStatus.Invalid,
                $"Falha ao consultar assinatura: {result.ErrorMessage}");
        }

        var status = result.StandardOutput
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .LastOrDefault();

        return status switch
        {
            "Valid" => new SignatureVerification(SignatureStatus.Valid),
            "NotSigned" => new SignatureVerification(SignatureStatus.NotSigned, "Arquivo sem assinatura digital."),
            _ => new SignatureVerification(SignatureStatus.Invalid, $"Status da assinatura: '{status ?? "vazio"}'."),
        };
    }
}
