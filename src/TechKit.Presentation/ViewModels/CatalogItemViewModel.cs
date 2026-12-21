using CommunityToolkit.Mvvm.ComponentModel;
using TechKit.Core.Catalog;

namespace TechKit.Presentation.ViewModels;

/// <summary>Item do catálogo exibido na grade, com estado de seleção e andamento da instalação.</summary>
public sealed partial class CatalogItemViewModel : ObservableObject
{
    private readonly string _searchBlob;

    public CatalogItemViewModel(CatalogItem item, string categoryId, string categoryName)
    {
        ArgumentNullException.ThrowIfNull(item);
        Item = item;
        CategoryId = categoryId;
        CategoryName = categoryName;

        var parts = new List<string?>
        {
            item.Id,
            item.Name,
            categoryId,
            categoryName,
            item.Notes,
            item.Winget,
            item.Choco,
            item.Subcategory,
            PackagesSummary,
        };
        if (item.Tags is not null)
        {
            parts.AddRange(item.Tags);
        }

        _searchBlob = string.Join('\n', parts.Where(static part => !string.IsNullOrWhiteSpace(part)));
    }

    /// <summary>Item original do catálogo (enviado ao serviço de instalação).</summary>
    public CatalogItem Item { get; }

    public string Id => Item.Id;

    public string Name => Item.Name;

    public string CategoryId { get; }

    public string CategoryName { get; }

    public string Homepage => Item.Homepage;

    public bool RequiresAdmin => Item.RequiresAdmin;

    /// <summary>Rótulo curto exibido na grade para itens que exigem administrador.</summary>
    public string AdminLabel => RequiresAdmin ? "Admin" : string.Empty;

    public string Notes => Item.Notes ?? string.Empty;

    public string PackagesSummary
    {
        get
        {
            var parts = new List<string>(4);
            if (!string.IsNullOrWhiteSpace(Item.Winget))
            {
                parts.Add($"winget: {Item.Winget}");
            }

            if (!string.IsNullOrWhiteSpace(Item.Choco))
            {
                parts.Add($"choco: {Item.Choco}");
            }

            if (!string.IsNullOrWhiteSpace(Item.Download))
            {
                parts.Add("download direto");
            }

            if (parts.Count == 0)
            {
                parts.Add("site oficial");
            }

            return string.Join(" · ", parts);
        }
    }

    [ObservableProperty]
    private bool isSelected;

    [ObservableProperty]
    private string status = "Pronto";

    [ObservableProperty]
    private string statusDetail = string.Empty;

    /// <summary>Busca no nome, id, categoria, pacotes, tags e notas (sem diferenciar maiúsculas).</summary>
    public bool Matches(string term) =>
        _searchBlob.Contains(term, StringComparison.OrdinalIgnoreCase);
}
