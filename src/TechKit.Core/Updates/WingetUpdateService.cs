using System.Text.RegularExpressions;
using TechKit.Core.Abstractions;

namespace TechKit.Core.Updates;

/// <summary>Atualização disponível reportada pelo winget.</summary>
public sealed record SoftwareUpdate(
    string Name,
    string PackageId,
    string CurrentVersion,
    string AvailableVersion,
    string Source);

/// <summary>Serviço de verificação e aplicação de atualizações de softwares instalados.</summary>
public interface IUpdateService
{
    Task<IReadOnlyList<SoftwareUpdate>> CheckUpdatesAsync(CancellationToken cancellationToken = default);

    Task<ProcessResult> UpgradeAllAsync(CancellationToken cancellationToken = default);

    Task<ProcessResult> UpgradePackageAsync(string packageId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Verifica e aplica atualizações usando <c>winget upgrade</c>.
/// O parser lê as colunas pela linha separadora (independente do idioma dos cabeçalhos).
/// </summary>
public sealed partial class WingetUpdateService : IUpdateService
{
    private static readonly TimeSpan CheckTimeout = TimeSpan.FromMinutes(3);
    private static readonly TimeSpan UpgradeTimeout = TimeSpan.FromMinutes(45);

    // Palavras de cabeçalho em inglês e português; usadas apenas no fallback sem separador.
    private static readonly HashSet<string> HeaderTokens = new(StringComparer.OrdinalIgnoreCase)
    {
        "Name", "Nome", "Id", "Identificador", "Identifier",
        "Version", "Versão", "Versao", "Available", "Disponível", "Disponivel",
        "Source", "Origem", "Package", "Pacote",
    };

    private readonly IProcessRunner _processRunner;
    private readonly ISystemEnvironment _environment;

    public WingetUpdateService(IProcessRunner processRunner, ISystemEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(processRunner);
        ArgumentNullException.ThrowIfNull(environment);
        _processRunner = processRunner;
        _environment = environment;
    }

    public async Task<IReadOnlyList<SoftwareUpdate>> CheckUpdatesAsync(CancellationToken cancellationToken = default)
    {
        var winget = RequireWinget();
        var result = await _processRunner
            .RunAsync(
                new ProcessRequest(
                    winget,
                    [
                        "upgrade",
                        "--include-unknown",
                        "--accept-source-agreements",
                        "--disable-interactivity",
                    ],
                    CheckTimeout),
                cancellationToken)
            .ConfigureAwait(false);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Falha ao verificar atualizações (código {result.ExitCode}): {result.ErrorMessage}");
        }

        return ParseUpgradeOutput(result.StandardOutput);
    }

    public Task<ProcessResult> UpgradeAllAsync(CancellationToken cancellationToken = default)
    {
        var winget = RequireWinget();
        return _processRunner.RunAsync(
            new ProcessRequest(
                winget,
                [
                    "upgrade",
                    "--all",
                    "--include-unknown",
                    "--silent",
                    "--accept-package-agreements",
                    "--accept-source-agreements",
                    "--disable-interactivity",
                ],
                UpgradeTimeout),
            cancellationToken);
    }

    public Task<ProcessResult> UpgradePackageAsync(string packageId, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(packageId);
        var winget = RequireWinget();
        return _processRunner.RunAsync(
            new ProcessRequest(
                winget,
                [
                    "upgrade",
                    "--id",
                    packageId,
                    "--exact",
                    "--silent",
                    "--accept-package-agreements",
                    "--accept-source-agreements",
                    "--disable-interactivity",
                ],
                UpgradeTimeout),
            cancellationToken);
    }

    /// <summary>Interpreta a saída tabular de <c>winget upgrade</c>.</summary>
    public static IReadOnlyList<SoftwareUpdate> ParseUpgradeOutput(string output)
    {
        if (string.IsNullOrWhiteSpace(output))
        {
            return [];
        }

        var cleaned = AnsiEscapeRegex().Replace(output, string.Empty);
        cleaned = cleaned.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
        var lines = cleaned.Split('\n');

        var separatorIndex = -1;
        var columnStarts = Array.Empty<int>();

        for (var i = 0; i < lines.Length; i++)
        {
            var line = StripControlCharacters(lines[i]);
            if (!SeparatorLineRegex().IsMatch(line))
            {
                continue;
            }

            var runs = DashRunRegex().Matches(line);
            if (runs.Count >= 5)
            {
                separatorIndex = i;
                columnStarts = runs.Select(static match => match.Index).ToArray();
                break;
            }
        }

        if (separatorIndex < 0)
        {
            return ParseByWhitespace(lines);
        }

        var updates = new List<SoftwareUpdate>();
        for (var i = separatorIndex + 1; i < lines.Length; i++)
        {
            var line = StripControlCharacters(lines[i]);
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('-'))
            {
                continue;
            }

            var columns = new string[columnStarts.Length];
            for (var column = 0; column < columnStarts.Length; column++)
            {
                var start = columnStarts[column];
                if (start >= line.Length)
                {
                    columns[column] = string.Empty;
                    continue;
                }

                var end = column + 1 < columnStarts.Length ? columnStarts[column + 1] : line.Length;
                end = Math.Min(end, line.Length);
                columns[column] = line[start..end].Trim();
            }

            if (columns.Length < 5
                || string.IsNullOrWhiteSpace(columns[0])
                || string.IsNullOrWhiteSpace(columns[1])
                || string.IsNullOrWhiteSpace(columns[2])
                || string.IsNullOrWhiteSpace(columns[3]))
            {
                continue;
            }

            updates.Add(new SoftwareUpdate(
                columns[0],
                columns[1],
                columns[2],
                columns[3],
                columns[4]));
        }

        return updates;
    }

    private static List<SoftwareUpdate> ParseByWhitespace(string[] lines)
    {
        var updates = new List<SoftwareUpdate>();
        foreach (var rawLine in lines)
        {
            var line = StripControlCharacters(rawLine);
            if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith('-'))
            {
                continue;
            }

            var parts = ColumnSplitRegex().Split(line.Trim());
            if (parts.Length < 5 || LooksLikeHeader(parts))
            {
                continue;
            }

            var offset = parts.Length - 5;
            updates.Add(new SoftwareUpdate(
                string.Join("  ", parts.Take(offset + 1)),
                parts[offset + 1],
                parts[offset + 2],
                parts[offset + 3],
                parts[offset + 4]));
        }

        return updates;
    }

    private static bool LooksLikeHeader(string[] parts)
    {
        var limit = Math.Min(parts.Length, 5);
        for (var i = 0; i < limit; i++)
        {
            if (HeaderTokens.Contains(parts[i].Trim()))
            {
                return true;
            }
        }

        return false;
    }

    private string RequireWinget()
    {
        var winget = _environment.FindExecutable("winget");
        if (winget is null)
        {
            throw new InvalidOperationException("winget não está disponível nesta máquina.");
        }

        return winget;
    }

    private static string StripControlCharacters(string line)
    {
        if (line.Length == 0)
        {
            return line;
        }

        var builder = new System.Text.StringBuilder(line.Length);
        foreach (var ch in line)
        {
            if (ch == '\t' || !char.IsControl(ch))
            {
                builder.Append(ch);
            }
        }

        return builder.ToString();
    }

    [GeneratedRegex("\\x1B\\[[0-9;?]*[ -/]*[@-~]", RegexOptions.CultureInvariant)]
    private static partial Regex AnsiEscapeRegex();

    [GeneratedRegex("^\\s*-{2,}(?:\\s+-{2,})+\\s*$", RegexOptions.CultureInvariant)]
    private static partial Regex SeparatorLineRegex();

    [GeneratedRegex("-+", RegexOptions.CultureInvariant)]
    private static partial Regex DashRunRegex();

    [GeneratedRegex("\\s{2,}", RegexOptions.CultureInvariant)]
    private static partial Regex ColumnSplitRegex();
}
