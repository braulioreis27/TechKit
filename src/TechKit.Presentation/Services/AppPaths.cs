namespace TechKit.Presentation.Services;

/// <summary>Caminhos padrão usados pelo app e pela CLI.</summary>
public static class AppPaths
{
    /// <summary>Arquivo JSONL com o histórico de operações.</summary>
    public static string OperationLogPath
    {
        get
        {
            var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(localAppData, "TechKit", "logs", "operations.jsonl");
        }
    }
}
