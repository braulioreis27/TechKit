namespace TechKit.Presentation.Services;

/// <summary>Reinicia o aplicativo com privilégios administrativos quando suportado.</summary>
public interface IElevationService
{
    /// <summary>Verdadeiro quando o processo atual já está elevado.</summary>
    bool IsElevated { get; }

    /// <summary>
    /// Inicia uma nova instância elevada. Retorna verdadeiro quando o novo processo foi criado
    /// (o chamador deve encerrar a instância atual).
    /// </summary>
    Task<bool> RestartElevatedAsync();
}

/// <summary>Controla o ciclo de vida da aplicação (encerrar após elevação/erro fatal).</summary>
public interface IAppHost
{
    /// <summary>Encerra a aplicação atual.</summary>
    void Shutdown();
}
