using TechKit.Core.Catalog;

namespace TechKit.Core.Tests;

public sealed class CatalogLoaderTests
{
    [Fact]
    public void LoadsRealCatalogAndPassesValidation()
    {
        var catalogDirectory = CatalogLocator.FindCatalogDirectory();
        var catalog = new CatalogLoader().LoadFromDirectory(catalogDirectory);
        var validation = CatalogValidator.Validate(catalog);

        Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Errors));
        Assert.True(catalog.Categories.Count >= 20);
        Assert.True(catalog.AllItems.Count >= 100);
        Assert.Contains(catalog.Kits, static kit => kit.Id == "essenciais-clientes");
        Assert.Equal("Microsoft.Teams", catalog.GetItem("microsoft-teams").Winget);
        var skype = Assert.Single(catalog.Retired, static item => item.Id == "skype");
        Assert.Contains("microsoft-teams", skype.ReplacedBy);
    }

    [Fact]
    public void LoadsCategoriesRetiredAndKitsFromDirectory()
    {
        using var temp = new TempDirectory();
        var catalogDir = Path.Combine(temp.Path, "catalog");
        var kitsDir = Path.Combine(catalogDir, "kits");
        Directory.CreateDirectory(kitsDir);

        File.WriteAllText(
            Path.Combine(catalogDir, "tools.yaml"),
            """
            id: tools
            name: Ferramentas
            items:
              - id: app-a
                name: App A
                homepage: https://example.com/a
                winget: Vendor.AppA
                choco: app-a
                download: https://example.com/a/setup.exe
                download_args: ["/S"]
                sha256: 0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef
                requires_admin: true
                notes: Nota teste
                tags: [util, teste]
            """);
        File.WriteAllText(
            Path.Combine(catalogDir, "_retired.yaml"),
            """
            retired:
              - id: old-app
                name: Old App
                since: "2025-01-01"
                reason: Descontinuado
                replaced_by: [app-a]
            """);
        File.WriteAllText(
            Path.Combine(kitsDir, "basico.yaml"),
            """
            id: basico
            name: Básico
            description: Kit de teste
            items: [app-a]
            """);

        var catalog = new CatalogLoader().LoadFromDirectory(catalogDir);

        var category = Assert.Single(catalog.Categories);
        Assert.Equal("tools", category.Id);
        var item = Assert.Single(category.Items);
        Assert.Equal("https://example.com/a", item.Homepage);
        Assert.Equal("Vendor.AppA", item.Winget);
        Assert.Equal("app-a", item.Choco);
        Assert.Equal("https://example.com/a/setup.exe", item.Download);
        Assert.Equal(["/S"], item.DownloadArgs);
        Assert.True(item.RequiresAdmin);
        Assert.Equal("Nota teste", item.Notes);
        Assert.Equal(["util", "teste"], item.Tags);
        var retired = Assert.Single(catalog.Retired);
        Assert.Equal(["app-a"], retired.ReplacedBy);
        var kit = Assert.Single(catalog.Kits);
        Assert.Equal("Kit de teste", kit.Description);
        Assert.Equal(["app-a"], kit.Items);
        Assert.True(CatalogValidator.Validate(catalog).IsValid);
    }

    [Fact]
    public void RetiredFileIsOptional()
    {
        using var temp = new TempDirectory();
        File.WriteAllText(
            Path.Combine(temp.Path, "tools.yaml"),
            """
            id: tools
            name: Ferramentas
            items:
              - id: app-a
                name: App A
                homepage: https://example.com/a
            """);

        var catalog = new CatalogLoader().LoadFromDirectory(temp.Path);

        Assert.Empty(catalog.Retired);
        Assert.Empty(catalog.Kits);
        Assert.Single(catalog.AllItems);
    }

    [Fact]
    public void MalformedYamlThrowsCatalogException()
    {
        using var temp = new TempDirectory();
        File.WriteAllText(Path.Combine(temp.Path, "broken.yaml"), "id: tools\nname: [sem fechar");

        var exception = Assert.Throws<CatalogException>(() => new CatalogLoader().LoadFromDirectory(temp.Path));
        Assert.Contains("broken.yaml", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingDirectoryThrowsCatalogException()
    {
        var missing = Path.Combine(Path.GetTempPath(), "techkit-missing-" + Guid.NewGuid().ToString("N"));

        Assert.Throws<CatalogException>(() => new CatalogLoader().LoadFromDirectory(missing));
    }
}
