using TechKit.Core.Catalog;

namespace TechKit.Core.Tests;

public sealed class CatalogLocatorTests
{
    [Fact]
    public void ExplicitDirectoryIsValidated()
    {
        using var temp = new TempDirectory();
        File.WriteAllText(Path.Combine(temp.Path, "_retired.yaml"), "retired: []\n");
        File.WriteAllText(Path.Combine(temp.Path, "tools.yaml"), "id: tools\nname: Tools\nitems: []\n");

        var located = CatalogLocator.FindCatalogDirectory(temp.Path);

        Assert.Equal(temp.Path, located);
    }

    [Fact]
    public void ExplicitDirectoryWithoutCatalogThrows()
    {
        using var temp = new TempDirectory();

        var exception = Assert.Throws<CatalogException>(() => CatalogLocator.FindCatalogDirectory(temp.Path));

        Assert.Contains("não contém um catálogo", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingExplicitDirectoryThrows()
    {
        var missing = Path.Combine(Path.GetTempPath(), "techkit-missing-" + Guid.NewGuid().ToString("N"));

        Assert.Throws<CatalogException>(() => CatalogLocator.FindCatalogDirectory(missing));
    }
}
