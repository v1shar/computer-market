using computer_market.Domain;

namespace computer_market.Infrastructure;

public static partial class ProductCatalog
{
    private static IReadOnlyList<Component> AdditionalProducts() =>
    [
        Cpu("AMD Ryzen 5 5600G", 8500, "AM4", 65, true, 60, 55, 58),
        Cpu("AMD Ryzen 9 7950X", 47999, "AM5", 170, true, 92, 100, 91),
        Cpu("AMD Ryzen 7 9800X3D", 48799, "AM5", 120, true, 95, 92, 100),
        Cpu("AMD Ryzen 7 7800X3D", 29800, "AM5", 120, true, 86, 85, 99),
        Cpu("AMD Ryzen 5 8600G", 14200, "AM5", 65, true, 78, 75, 76),
        Cpu("Intel Core i3-12100", 8000, "LGA1700", 89, true, 66, 49, 62),
        Cpu("Intel Core i5-12400F", 9400, "LGA1700", 117, false, 70, 65, 70),
        Cpu("Intel Core i9-13900K", 47799, "LGA1700", 253, true, 97, 99, 95),

        Board("ASUS PRIME A520M-K", 4900, "AM4", "DDR4", 64, "mATX"),
        Board("ASUS TUF GAMING B550-PLUS", 11600, "AM4", "DDR4", 128, "ATX"),
        Board("Gigabyte B550M DS3H", 7800, "AM4", "DDR4", 128, "mATX"),
        Board("Gigabyte A620M S2H", 6400, "AM5", "DDR5", 96, "mATX"),
        Board("ASRock B650M-HDV/M.2", 8600, "AM5", "DDR5", 128, "mATX"),
        Board("ASUS TUF GAMING X670E-PLUS WIFI", 24500, "AM5", "DDR5", 192, "ATX"),
        Board("MSI PRO B760M-P DDR4", 7200, "LGA1700", "DDR4", 128, "mATX"),
        Board("ASRock B760M Pro RS", 9900, "LGA1700", "DDR5", 192, "mATX"),
        Board("MSI PRO B760M-A WIFI DDR4", 12800, "LGA1700", "DDR4", 128, "mATX"),
        Board("MSI MAG Z790 TOMAHAWK WIFI", 23800, "LGA1700", "DDR5", 192, "ATX"),

        Ram("Crucial CT8G4DFRA32A", 1400, "DDR4", 8),
        Ram("Crucial CT16G4DFRA32A", 2450, "DDR4", 16),
        Ram("Kingston FURY Beast KF432C16BBK2/64", 9700, "DDR4", 64),
        Ram("Crucial CT8G48C40U5", 2200, "DDR5", 8),
        Ram("Crucial CT16G48C40U5", 3700, "DDR5", 16),
        Ram("Corsair Vengeance CMK32GX5M2B5600C36", 6900, "DDR5", 32),
        Ram("G.Skill Flare X5 F5-6000J3038F16GX2-FX5", 8100, "DDR5", 32),
        Ram("Crucial CT2K48G56C46U5", 18500, "DDR5", 96),

        Gpu("MSI GeForce GTX 1650 D6 VENTUS XS OCV1", 10500, 162, 75, 24, 21),
        Gpu("ASUS Dual GeForce RTX 3050 OC 6GB", 15900, 201, 70, 33, 35),
        Gpu("MSI GeForce RTX 3060 VENTUS 2X 12G OC", 21300, 235, 170, 52, 57),
        Gpu("ASUS Dual GeForce RTX 4070 OC 12GB", 43500, 267, 200, 85, 86),
        Gpu("Sapphire PULSE Radeon RX 6400 4GB", 8900, 170, 53, 19, 17),
        Gpu("ASRock Intel Arc A380 Challenger ITX OC 6GB", 19999, 190, 75, 28, 38),
        Gpu("ASRock Intel Arc B580 Challenger 12GB OC", 35799, 249, 190, 65, 69, 600),
        Gpu("Sapphire PULSE Radeon RX 7800 XT 16GB", 45500, 280, 263, 87, 75),

        Storage("Kingston A400 SA400S37/240G", 1600, "SATA", 240),
        Storage("Crucial BX500 CT480BX500SSD1", 2200, "SATA", 480),
        Storage("Samsung 870 EVO MZ-77E1T0BW", 5500, "SATA", 1000),
        Storage("Samsung 870 EVO MZ-77E2T0BW", 9800, "SATA", 2000),
        Storage("Kingston NV2 SNV2S/500G", 2450, "NVMe", 500),
        Storage("WD Black SN770 WDS100T3X0E", 5350, "NVMe", 1000),
        Storage("Samsung 990 PRO MZ-V9P2T0BW", 12600, "NVMe", 2000),
        Storage("Crucial P3 Plus CT4000P3PSSD8", 13900, "NVMe", 4000),

        Psu("Corsair CX450M", 3100, 450),
        Psu("Corsair RM1000e", 11600, 1000),
        Psu("be quiet! System Power 10 450W", 3100, 450),
        Psu("be quiet! Pure Power 12 M 650W", 7300, 650),
        Psu("be quiet! Pure Power 12 M 850W", 9700, 850),
        Psu("MSI MAG A550BN", 3450, 550),
        Psu("MSI MAG A650BN", 4100, 650),
        Psu("Seasonic FOCUS GX-850", 11200, 850),

        Case("DeepCool MATREXX 30", 2600, 250, 151, "mATX", "mITX"),
        Case("DeepCool MATREXX 40 3FS", 3750, 320, 165, "mATX", "mITX"),
        Case("DeepCool CC560", 4600, 370, 163, "ATX", "mATX", "mITX"),
        Case("DeepCool CH370", 5150, 320, 165, "mATX", "mITX"),
        Case("Montech AIR 903 MAX", 6900, 400, 180, "ATX", "mATX", "mITX"),
        Case("Corsair 4000D AIRFLOW", 7400, 360, 170, "ATX", "mATX", "mITX"),
        Case("Corsair 5000D AIRFLOW", 10200, 420, 170, "ATX", "mATX", "mITX"),
        Case("Fractal Design North", 11200, 355, 170, "ATX", "mATX", "mITX"),

        Cooler("DeepCool AG200", 1350, 133, "AM4", "AM5", "LGA1700"),
        Cooler("DeepCool AG300", 1550, 129, "AM4", "AM5", "LGA1700"),
        Cooler("DeepCool AG620", 3400, 157, "AM4", "AM5", "LGA1700"),
        Cooler("DeepCool AK620", 4550, 160, "AM4", "AM5", "LGA1700"),
        Cooler("Thermalright Assassin X 120 Refined SE", 1850, 148, "AM4", "AM5", "LGA1700"),
        Cooler("Thermalright Peerless Assassin 120 SE", 2950, 155, "AM4", "AM5", "LGA1700"),
        Cooler("Noctua NH-L9i-17xx", 4350, 37, "LGA1700"),
        Cooler("Noctua NH-D15 chromax.black", 10600, 165, "AM4", "AM5", "LGA1700"),
    ];

    private static Component Cpu(string name, decimal price, string socket, int watts,
        bool integrated, int single, int multi, int gaming) => new()
    {
        Name = name, Category = ComponentCategory.CPU, Price = price,
        Manufacturer = Brand(name), Socket = socket, PowerDrawWatts = watts,
        HasIntegratedGraphics = integrated, SingleCoreScore = single,
        MultiCoreScore = multi, GamingScore = gaming, PerformanceScore = multi
    };

    private static Component Board(string name, decimal price, string socket,
        string memoryType, int maxMemory, string formFactor) => new()
    {
        Name = name, Category = ComponentCategory.Motherboard, Price = price,
        Manufacturer = Brand(name), Socket = socket, MemoryType = memoryType,
        MaxMemoryCapacityGb = maxMemory, MotherboardFormFactor = formFactor,
        SupportedStorageInterfaces = ["SATA", "NVMe"], PowerDrawWatts = 40
    };

    private static Component Ram(string name, decimal price, string memoryType, int capacity) => new()
    {
        Name = name, Category = ComponentCategory.RAM, Price = price,
        Manufacturer = Brand(name), MemoryType = memoryType, MemoryCapacityGb = capacity,
        PowerDrawWatts = capacity >= 32 ? 12 : 8,
        PerformanceScore = capacity switch { <= 8 => 12, <= 16 => 25, <= 32 => 50, <= 64 => 75, _ => 95 }
    };

    private static Component Gpu(string name, decimal price, int length, int watts, int gaming, int workload, int? recommendedPsu = null) => new()
    {
        Name = name, Category = ComponentCategory.GPU, Price = price,
        Manufacturer = Brand(name), GpuLengthMm = length, PowerDrawWatts = watts,
        GamingScore = gaming, WorkloadScore = workload, PerformanceScore = gaming, RecommendedPsuWatts = recommendedPsu
    };

    private static Component Storage(string name, decimal price, string storageInterface, int capacity) => new()
    {
        Name = name, Category = ComponentCategory.Storage, Price = price,
        Manufacturer = Brand(name), StorageInterface = storageInterface, StorageCapacityGb = capacity,
        PowerDrawWatts = storageInterface == "NVMe" ? 8 : 4
    };

    private static Component Psu(string name, decimal price, int watts) => new()
    {
        Name = name, Category = ComponentCategory.PowerSupply, Price = price,
        Manufacturer = Brand(name), RatedPowerWatts = watts
    };

    private static Component Case(string name, decimal price, int maxGpu, int maxCooler, params string[] forms) => new()
    {
        Name = name, Category = ComponentCategory.Case, Price = price,
        Manufacturer = Brand(name), MaxGpuLengthMm = maxGpu, MaxCoolerHeightMm = maxCooler,
        SupportedMotherboardFormFactors = forms
    };

    private static Component Cooler(string name, decimal price, int height, params string[] sockets) => new()
    {
        Name = name, Category = ComponentCategory.CpuCooler, Price = price,
        Manufacturer = Brand(name), CoolerHeightMm = height, SupportedSockets = sockets,
        PowerDrawWatts = 3
    };

    private static string Brand(string name)
    {
        foreach (string brand in new[] { "be quiet!", "Cooler Master", "Fractal Design", "Lian Li", "WD Blue", "WD Black" })
        {
            if (name.StartsWith(brand + " ", StringComparison.Ordinal))
                return brand.StartsWith("WD", StringComparison.Ordinal) ? "WD" : brand;
        }

        return name[..name.IndexOf(' ')];
    }
}
