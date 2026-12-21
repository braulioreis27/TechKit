using TechKit.Core.Catalog;

namespace TechKit.Core.Tests;

public sealed class CatalogModelTests
{
    [Fact]
    public void RetiredSoftwareExposesReplacementIds()
    {
        var retired = new RetiredSoftware
        {
            Id = "skype",
            Name = "Skype",
            Since = "2025-05-05",
            Reason = "Descontinuado",
            ReplacedBy = ["microsoft-teams"],
        };

        Assert.Equal("skype", retired.Id);
        Assert.Equal(["microsoft-teams"], retired.ReplacedBy);
    }

    [Fact]
    public void CatalogItemOptionalPackageIdsCanBeNull()
    {
        var item = new CatalogItem
        {
            Id = "whatsapp",
            Name = "WhatsApp Desktop",
            Homepage = "https://www.whatsapp.com/download",
        };

        Assert.Null(item.Winget);
        Assert.Null(item.Choco);
        Assert.False(item.RequiresAdmin);
        Assert.Empty(item.DownloadArgs ?? []);
    }
}
