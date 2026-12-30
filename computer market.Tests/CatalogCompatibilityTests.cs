using computer_market.Domain;
using computer_market.Infrastructure;
using Microsoft.Data.Sqlite;

namespace computer_market.Tests;

public class CatalogCompatibilityTests
{
    [Fact]
    public void SeedRepairsIntelCoolersAlreadyInstalledInDatabase()
    {
        string path = Path.Combine(Path.GetTempPath(), $"computer-market-{Guid.NewGuid():N}.db");
        var repo = new SqliteCompRepo(path);
        try
        {
            repo.Initialize();
            var cooler = Find("DeepCool AG400");
            repo.AddComponent(new Component
            {
                Name = cooler.Name, Category = cooler.Category, Price = cooler.Price,
                SupportedSockets = ["AM4", "AM5"]
            });
            repo.SeedDemoCatalog([cooler], []);

            var updated = Assert.Single(repo.GetAll());
            Assert.Contains("LGA1700", updated.SupportedSockets);
            Assert.Null(CompatibilityChecker.CheckCompatibility(Find("Intel Core i3-12100"), updated));
        }
        finally
        {
            using var connection = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = path }.ToString());
            SqliteConnection.ClearPool(connection);
            File.Delete(path);
        }
    }

    [Theory]
    [InlineData("MSI PRO B760M-P DDR4", "Kingston FURY Beast KF432C16BBK2/16", "DeepCool AG400")]
    [InlineData("ASRock B760M Pro RS", "Kingston FURY Beast KF556C40BBK2-32", "DeepCool AK400")]
    public void IntelOfficeBuildWorksWithEitherMemoryPlatform(string board, string ram, string cooler)
    {
        var cpu = Find("Intel Core i3-12100");
        Component[] catalog = [
            cpu, Find(board), Find(ram), Find(cooler), Find("Crucial MX500 500 ГБ CT500MX500SSD1"),
            Find("Montech AIR 100 LITE"), Find("be quiet! System Power 10 550W")
        ];

        var build = BuildSelector.FindBest(catalog, catalog.Sum(p => p.Price), BuildProfile.Office, cpu);

        Assert.NotNull(build);
        Assert.Equal(7, build.Components.Count);
        Assert.Empty(build.GetCompatibility());
        Assert.Null(build.GetReplacementConflict(Find(board)));
    }

    [Fact]
    public void SocketNamesWithSpacesMatchAndWrongCoolerIsIdentified()
    {
        var cpu = new Component { Category = ComponentCategory.CPU, Socket = " LGA 1700 " };
        Assert.Null(CompatibilityChecker.CheckCompatibility(cpu, Find("MSI PRO B760M-P DDR4")));
        Assert.Null(CompatibilityChecker.CheckCompatibility(Find("DeepCool AG400"), cpu));

        var cooler = new Component { Name = "AM4-кулер", Category = ComponentCategory.CpuCooler, SupportedSockets = ["AM4"] };
        string? error = CompatibilityChecker.CheckCompatibility(cpu, cooler);
        Assert.Contains("AM4-кулер", error);
        Assert.Equal(error, CompatibilityChecker.CheckCompatibility(cooler, cpu));
    }

    [Fact]
    public void ReplacementFilterChecksMemoryCaseStorageAndPower()
    {
        var build = new PCbuild();
        foreach (var name in new[]
        {
            "Intel Core i3-12100", "MSI PRO B760M-P DDR4", "Kingston FURY Beast KF432C16BBK2/16",
            "Montech AIR 100 LITE", "Crucial MX500 500 ГБ CT500MX500SSD1", "DeepCool AG400",
            "be quiet! System Power 10 550W"
        })
            build.SetComponent(Find(name));

        Assert.Contains("DDR5", build.GetReplacementConflict(Find("ASRock B760M Pro RS")));
        Assert.Contains("форм-фактор", build.GetReplacementConflict(new Component
        {
            Category = ComponentCategory.Motherboard, Socket = "LGA1700", MemoryType = "DDR4",
            MaxMemoryCapacityGb = 64, MotherboardFormFactor = "ATX",
            SupportedStorageInterfaces = ["SATA", "NVMe"]
        }));
        Assert.Contains("интерфейс", build.GetReplacementConflict(new Component
        {
            Category = ComponentCategory.Storage, StorageInterface = "SAS"
        }));
        Assert.Contains("длина", build.GetReplacementConflict(new Component
        {
            Category = ComponentCategory.GPU, GpuLengthMm = 331
        })?.ToLowerInvariant());
        Assert.Contains("Требуется", build.GetReplacementConflict(new Component
        {
            Category = ComponentCategory.GPU, GpuLengthMm = 240, PowerDrawWatts = 500
        }));
        Assert.Contains("высота", build.GetReplacementConflict(new Component
        {
            Category = ComponentCategory.CpuCooler, CoolerHeightMm = 162, SupportedSockets = ["LGA1700"]
        })?.ToLowerInvariant());
        Assert.Empty(build.GetCompatibility());
    }

    [Fact]
    public void PriceFilterIncludesBothBoundariesAndRepeatedPrices()
    {
        var sorted = CatalogAlgorithms.SortByPrice([new Component { Price = 400m },
            new Component { Price = 100m }, new Component { Price = 200m }, new Component { Price = 200m }]);

        Assert.Equal(new[] { 200m, 200m, 400m },
            CatalogAlgorithms.FindInPriceRange(sorted, 200m, 400m).Select(part => part.Price));
        Assert.Empty(CatalogAlgorithms.FindInPriceRange(sorted, 400m, 200m));
    }

    private static Component Find(string name) => ProductCatalog.Create().Single(part => part.Name == name);
}
