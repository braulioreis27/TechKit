using TechKit.Core.Installation;

namespace TechKit.Presentation.Services;

/// <summary>Diálogos modais da interface (confirmação de download/site e mensagens).</summary>
public interface IDialogService
{
    /// <summary>Pede confirmação explícita antes de baixar um instalador ou abrir o site oficial.</summary>
    Task<bool> ConfirmAsync(InstallConfirmation confirmation, CancellationToken cancellationToken = default);

    /// <summary>Pede confirmação para uma ação administrativa (ex.: atualizar pacotes).</summary>
    Task<bool> ConfirmActionAsync(string title, string message);

    /// <summary>Exibe uma mensagem informativa.</summary>
    Task ShowInfoAsync(string title, string message);

    /// <summary>Exibe uma mensagem de erro.</summary>
    Task ShowErrorAsync(string title, string message);
}
