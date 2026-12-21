using TechKit.Core.Catalog;
using TechKit.Core.Kits;

namespace TechKit.Core.Tests;

public sealed class CatalogValidatorTests
{
    [Fact]
    public void AcceptsValidCatalog()
    {
        var catalog = BuildCatalog();

        var result = CatalogValidator.Validate(catalog);

        Assert.True(result.IsValid, string.Join(Environment.NewLine, result.Errors));
    }

    [Fact]
    public void RejectsDuplicateItemIdsAndInvalidFields()
    {
        var item = new CatalogItem
        {
            Id = "App_Invalido",
            Name = "",
            Homepage = "http://example.com/app",
            Download = "ftp://example.com/app.exe",
            Sha256 = "nao-e-hash",
            Winget = "Vendor.App 1",
            Choco = "INVALID PKG",
        };
        var duplicate = new CatalogItem
        {
            Id = "app",
            Name = "App",
            Homepage = "https://example.com/app",
            Winget = "Vendor.App.1",
        };
        var catalog = new CatalogData(
            [
                Category("cat", "Cat", item, duplicate),
                Category("cat2", "Cat 2", Item("app", "Outro", "https://example.com/outro")),
            ],
            [],
            []);

        var errors = CatalogValidator.Validate(catalog).Errors;

        Assert.Contains(errors, static error => error.Contains("fora do padrão slug", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("nome obrigatório", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("homepage deve ser uma URL https", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("download deve ser uma URL https", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("sha256 inválido", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id winget inválido", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id Chocolatey inválido", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id duplicado", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("versão fixa", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsDeniedPolicyHosts()
    {
        var item = new CatalogItem
        {
            Id = "pago",
            Name = "Pago",
            Homepage = "https://bios-pw.org/",
            Download = "https://www.terabox.com/s/abc",
        };
        var catalog = new CatalogData([Category("cat", "Cat", item)], [], []);

        var errors = CatalogValidator.Validate(catalog).Errors;

        Assert.Contains(errors, static error => error.Contains("proibido", StringComparison.Ordinal));
    }

    [Fact]
    public void AcceptsAllowedVersionedWingetIds()
    {
        var runtime = Item(
            "dotnet-desktop-runtime",
            ".NET Desktop Runtime 10",
            "https://dotnet.microsoft.com/download",
            winget: "Microsoft.DotNet.DesktopRuntime.10");
        var catalog = new CatalogData([Category("runtimes", "Runtimes", runtime)], [], []);

        Assert.True(CatalogValidator.Validate(catalog).IsValid);
    }

    [Fact]
    public void RejectsDuplicateWingetAndChocoIds()
    {
        var first = TestCatalog.Item("a", winget: "Vendor.App", choco: "vendor-app");
        var second = TestCatalog.Item("b", winget: "Vendor.App", choco: "vendor-app");
        var catalog = new CatalogData([Category("cat", "Cat", first, second)], [], []);

        var errors = CatalogValidator.Validate(catalog).Errors;

        Assert.Contains(errors, static error => error.Contains("id winget duplicado", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id Chocolatey duplicado", StringComparison.Ordinal));
    }

    [Fact]
    public void ValidatesRetiredEntries()
    {
        var catalog = new CatalogData(
            [Category("cat", "Cat", TestCatalog.Item("ativo"))],
            [],
            [
                new RetiredSoftware
                {
                    Id = "ativo",
                    Name = "Ativo",
                    Since = "2025-13-40",
                    Reason = "",
                    ReplacedBy = ["inexistente"],
                },
                new RetiredSoftware
                {
                    Id = "velho",
                    Name = "Velho",
                    Since = "2024",
                    Reason = "Fim de vida",
                    ReplacedBy = ["velho"],
                },
            ]);

        var errors = CatalogValidator.Validate(catalog).Errors;

        Assert.Contains(errors, static error => error.Contains("ainda está ativo", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("motivo obrigatório", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("data inválida", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("inexistente", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("substituir a si mesmo", StringComparison.Ordinal));
    }

    [Fact]
    public void ValidatesKits()
    {
        var catalog = new CatalogData(
            [Category("cat", "Cat", TestCatalog.Item("ativo"))],
            [
                new KitDefinition { Id = "kit-a", Name = "Kit A", Items = ["ativo", "ativo"] },
                new KitDefinition { Id = "kit-a", Name = "Kit Duplicado", Items = ["nao-existe"] },
                new KitDefinition { Id = "Kit_Invalido", Name = "Inválido", Items = [] },
            ],
            []);

        var errors = CatalogValidator.Validate(catalog).Errors;

        Assert.Contains(errors, static error => error.Contains("item repetido", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id duplicado", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("item inexistente", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("kit sem itens", StringComparison.Ordinal));
        Assert.Contains(errors, static error => error.Contains("id inválido", StringComparison.Ordinal));
    }

    [Fact]
    public void RejectsEmptyCatalog()
    {
        var catalog = new CatalogData([], [], []);

        var result = CatalogValidator.Validate(catalog);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, static error => error.Contains("Nenhuma categoria", StringComparison.Ordinal));
    }

    private static CatalogCategory Category(string id, string name, params CatalogItem[] items) =>
        new() { Id = id, Name = name, Items = items };

    private static CatalogItem Item(
        string id,
        string name,
        string homepage,
        string? winget = null,
        string? choco = null) =>
        new()
        {
            Id = id,
            Name = name,
            Homepage = homepage,
            Winget = winget,
            Choco = choco,
        };

    private static CatalogData BuildCatalog() =>
        new(
            [
                Category(
                    "cat",
                    "Categoria",
                    new CatalogItem
                    {
                        Id = "app-a",
                        Name = "App A",
                        Homepage = "https://example.com/a",
                        Winget = "Vendor.AppA",
                        Choco = "app-a",
                        Download = "https://example.com/a/setup.exe",
                        DownloadArgs = ["/S"],
                        Sha256 = new string('a', 64),
                        RequiresAdmin = true,
                    }),
            ],
            [new KitDefinition { Id = "kit-a", Name = "Kit A", Items = ["app-a"] }],
            [
                new RetiredSoftware
                {
                    Id = "old-app",
                    Name = "Old App",
                    Since = "2025-01-01",
                    Reason = "Descontinuado",
                    ReplacedBy = ["app-a"],
                },
            ]);
}
