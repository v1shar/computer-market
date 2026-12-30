using computer_market.Domain;

namespace computer_market.Infrastructure;

public static partial class ProductCatalog
{
    public static IReadOnlyList<Component> Create() => ApplyCatalogPrices(
    [
        new Component
        {
            Category = ComponentCategory.CPU,
            Name = "AMD Ryzen 5 5600",
            Price = 6500m,
            Manufacturer = "AMD", SingleCoreScore = 63, MultiCoreScore = 57, GamingScore = 55,
            Socket = "AM4",
            PowerDrawWatts = 65,
            PerformanceScore = 55,
        },
        new Component
        {
            Category = ComponentCategory.CPU,
            Name = "AMD Ryzen 5 7600",
            Price = 12500m,
            Manufacturer = "AMD", HasIntegratedGraphics = true, SingleCoreScore = 82, MultiCoreScore = 89, GamingScore = 85,
            Socket = "AM5",
            PowerDrawWatts = 65,
            PerformanceScore = 85,
        },
        new Component
        {
            Category = ComponentCategory.Motherboard,
            Name = "MSI B550M PRO-VDH",
            Manufacturer = "MSI",
            Price = 6200m,
            Socket = "AM4",
            MemoryType = "DDR4",
            MaxMemoryCapacityGb = 128,
            MotherboardFormFactor = "mATX",
            SupportedStorageInterfaces = ["SATA", "NVMe"],
            PowerDrawWatts = 35,
        },
        new Component
        {
            Category = ComponentCategory.Motherboard,
            Name = "MSI PRO B650M-A WIFI",
            Manufacturer = "MSI",
            Price = 10500m,
            Socket = "AM5",
            MemoryType = "DDR5",
            MaxMemoryCapacityGb = 256,
            MotherboardFormFactor = "mATX",
            SupportedStorageInterfaces = ["SATA", "NVMe"],
            PowerDrawWatts = 45,
        },
        new Component
        {
            Category = ComponentCategory.RAM,
            Name = "Kingston FURY Beast KF432C16BBK2/16",
            Manufacturer = "Kingston",
            Price = 2600m,
            MemoryType = "DDR4",
            MemoryCapacityGb = 16,
            PerformanceScore = 25,
            PowerDrawWatts = 8,
        },
        new Component
        {
            Category = ComponentCategory.RAM,
            Name = "Kingston FURY Beast KF556C40BBK2-32",
            Manufacturer = "Kingston",
            Price = 5600m,
            MemoryType = "DDR5",
            MemoryCapacityGb = 32,
            PerformanceScore = 50,
            PowerDrawWatts = 12,
        },
        new Component
        {
            Category = ComponentCategory.GPU,
            Name = "MSI RTX 4060 VENTUS 2X BLACK 8G OC",
            Price = 15500m,
            Manufacturer = "MSI", GamingScore = 62, WorkloadScore = 66,
            GpuLengthMm = 199,
            PowerDrawWatts = 120,
            PerformanceScore = 62,
        },
        new Component
        {
            Category = ComponentCategory.GPU,
            Name = "Sapphire PULSE Radeon RX 7600 8 ГБ",
            Price = 32000m,
            Manufacturer = "Sapphire", GamingScore = 60, WorkloadScore = 51,
            GpuLengthMm = 240,
            PowerDrawWatts = 185,
            PerformanceScore = 60,
        },
        new Component
        {
            Category = ComponentCategory.Storage,
            Name = "Crucial MX500 500 ГБ CT500MX500SSD1",
            Manufacturer = "Crucial",
            Price = 2500m,
            StorageInterface = "SATA",
            StorageCapacityGb = 500,
            PowerDrawWatts = 4,
            PerformanceScore = 25,
        },
        new Component
        {
            Category = ComponentCategory.Storage,
            Name = "Samsung 980 1 ТБ MZ-V8V1T0BW",
            Manufacturer = "Samsung",
            Price = 5000m,
            StorageInterface = "NVMe",
            StorageCapacityGb = 1000,
            PowerDrawWatts = 8,
            PerformanceScore = 55,
        },
        new Component
        {
            Category = ComponentCategory.PowerSupply,
            Name = "be quiet! System Power 10 550W",
            Manufacturer = "be quiet!",
            Price = 3500m,
            RatedPowerWatts = 550,
        },
        new Component
        {
            Category = ComponentCategory.PowerSupply,
            Name = "Corsair RM750e 750W",
            Price = 6500m,
            Manufacturer = "Corsair",
            RatedPowerWatts = 750,
        },
        new Component
        {
            Category = ComponentCategory.Case,
            Name = "Montech AIR 100 LITE",
            Manufacturer = "Montech",
            Price = 3000m,
            SupportedMotherboardFormFactors = ["mATX"],
            MaxGpuLengthMm = 330,
            MaxCoolerHeightMm = 161,
        },
        new Component
        {
            Category = ComponentCategory.Case,
            Name = "Montech AIR 903 BASE",
            Manufacturer = "Montech",
            Price = 5600m,
            SupportedMotherboardFormFactors = ["ATX", "mATX"],
            MaxGpuLengthMm = 400,
            MaxCoolerHeightMm = 180,
        },
        new Component
        {
            Category = ComponentCategory.CpuCooler,
            Name = "DeepCool AG400",
            Manufacturer = "DeepCool",
            Price = 1800m,
            SupportedSockets = ["AM4", "AM5", "LGA1700"],
            CoolerHeightMm = 150,
            PowerDrawWatts = 3,
        },
        new Component
        {
            Category = ComponentCategory.CpuCooler,
            Name = "DeepCool AK400",
            Manufacturer = "DeepCool",
            Price = 3400m,
            SupportedSockets = ["AM4", "AM5", "LGA1700"],
            CoolerHeightMm = 155,
            PowerDrawWatts = 5,
        },
        ..AdditionalProducts(),
    ]);
}
