using computer_market.Domain;

namespace computer_market.Infrastructure;

public static class DemoCatalog
{
    public static IReadOnlyList<Component> Create() =>
    [
        new Component
        {
            Category = ComponentCategory.CPU,
            Name = "Процессор AM4",
            Price = 6500m,
            Socket = "AM4",
            PowerDrawWatts = 65,
            PerformanceScore = 55,
        },
        new Component
        {
            Category = ComponentCategory.CPU,
            Name = "Процессор AM5",
            Price = 12500m,
            Socket = "AM5",
            PowerDrawWatts = 105,
            PerformanceScore = 85,
        },
        new Component
        {
            Category = ComponentCategory.Motherboard,
            Name = "Плата AM4 mATX",
            Price = 6200m,
            Socket = "AM4",
            MemoryType = "DDR4",
            MaxMemoryCapacityGb = 64,
            MotherboardFormFactor = "mATX",
            SupportedStorageInterfaces = ["SATA", "NVMe"],
            PowerDrawWatts = 35,
        },
        new Component
        {
            Category = ComponentCategory.Motherboard,
            Name = "Плата AM5 ATX",
            Price = 10500m,
            Socket = "AM5",
            MemoryType = "DDR5",
            MaxMemoryCapacityGb = 128,
            MotherboardFormFactor = "ATX",
            SupportedStorageInterfaces = ["SATA", "NVMe"],
            PowerDrawWatts = 45,
        },
        new Component
        {
            Category = ComponentCategory.RAM,
            Name = "Комплект DDR4 16 ГБ",
            Price = 2600m,
            MemoryType = "DDR4",
            MemoryCapacityGb = 16,
            PerformanceScore = 25,
            PowerDrawWatts = 8,
        },
        new Component
        {
            Category = ComponentCategory.RAM,
            Name = "Комплект DDR5 32 ГБ",
            Price = 5600m,
            MemoryType = "DDR5",
            MemoryCapacityGb = 32,
            PerformanceScore = 50,
            PowerDrawWatts = 12,
        },
        new Component
        {
            Category = ComponentCategory.GPU,
            Name = "Видеокарта Compact",
            Price = 15500m,
            GpuLengthMm = 220,
            PowerDrawWatts = 120,
            PerformanceScore = 55,
        },
        new Component
        {
            Category = ComponentCategory.GPU,
            Name = "Видеокарта Performance",
            Price = 32000m,
            GpuLengthMm = 295,
            PowerDrawWatts = 240,
            PerformanceScore = 90,
        },
        new Component
        {
            Category = ComponentCategory.Storage,
            Name = "SSD SATA 500 ГБ",
            Price = 2500m,
            StorageInterface = "SATA",
            StorageCapacityGb = 500,
            PowerDrawWatts = 4,
            PerformanceScore = 25,
        },
        new Component
        {
            Category = ComponentCategory.Storage,
            Name = "SSD NVMe 1 ТБ",
            Price = 5000m,
            StorageInterface = "NVMe",
            StorageCapacityGb = 1000,
            PowerDrawWatts = 8,
            PerformanceScore = 55,
        },
        new Component
        {
            Category = ComponentCategory.PowerSupply,
            Name = "Блок питания 500 Вт",
            Price = 3500m,
            RatedPowerWatts = 500,
        },
        new Component
        {
            Category = ComponentCategory.PowerSupply,
            Name = "Блок питания 750 Вт",
            Price = 6500m,
            RatedPowerWatts = 750,
        },
        new Component
        {
            Category = ComponentCategory.Case,
            Name = "Корпус Compact",
            Price = 3000m,
            SupportedMotherboardFormFactors = ["mATX"],
            MaxGpuLengthMm = 250,
            MaxCoolerHeightMm = 145,
        },
        new Component
        {
            Category = ComponentCategory.Case,
            Name = "Корпус Tower",
            Price = 5600m,
            SupportedMotherboardFormFactors = ["ATX", "mATX"],
            MaxGpuLengthMm = 340,
            MaxCoolerHeightMm = 175,
        },
        new Component
        {
            Category = ComponentCategory.CpuCooler,
            Name = "Кулер Low Profile",
            Price = 1800m,
            SupportedSockets = ["AM4", "AM5"],
            CoolerHeightMm = 115,
            PowerDrawWatts = 3,
        },
        new Component
        {
            Category = ComponentCategory.CpuCooler,
            Name = "Кулер Tower",
            Price = 3400m,
            SupportedSockets = ["AM4", "AM5"],
            CoolerHeightMm = 160,
            PowerDrawWatts = 5,
        },
    ];
}
