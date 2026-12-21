namespace TechKit.Core.Abstractions;

/// <summary>Acesso ao ambiente do sistema operacional, isolado para permitir testes sem tocar na máquina.</summary>
public interface ISystemEnvironment
{
    /// <summary>Verdadeiro quando o processo roda em Windows.</summary>
    bool IsWindows { get; }

    /// <summary>Verdadeiro quando o processo atual está elevado (administrador).</summary>
    bool IsAdministrator { get; }

    /// <summary>Localiza um executável no PATH (ou em caminhos padrão do Windows); nulo se ausente.</summary>
    string? FindExecutable(string fileName);

    /// <summary>Abre uma URL no navegador padrão do usuário.</summary>
    void OpenUrl(string url);

    /// <summary>Diretório base para arquivos temporários do TechKit.</summary>
    string TemporaryDirectory { get; }
}
