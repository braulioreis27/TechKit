using System.Globalization;

namespace TechKit.Cli;

/// <summary>Ponto de entrada da CLI (scaffold da Fase 0; comandos completos chegam na Fase 2).</summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] is "version" or "--version" or "-v")
        {
            Console.WriteLine(
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"TechKit CLI 0.1.0-alpha (Fase 0) - {Environment.Version}"));
            return 0;
        }

        Console.WriteLine("TechKit CLI");
        Console.WriteLine("Uso: techkit version");
        Console.WriteLine("Comandos de catálogo/instalação serão adicionados na Fase 2.");
        return 0;
    }
}
