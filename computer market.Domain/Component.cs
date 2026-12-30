namespace computer_market.Domain;

public class Component
{
    public int Id { get; set; }
    public ComponentCategory Category { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public byte[]? ImageBytes { get; set; }
    public string? Manufacturer { get; set; }
    public bool HasIntegratedGraphics { get; set; }
    public int? SingleCoreScore { get; set; }
    public int? MultiCoreScore { get; set; }
    public int? GamingScore { get; set; }
    public int? WorkloadScore { get; set; }
    public int? PerformanceScore { get; set; }

    public string? Socket { get; set; }
    public string? MemoryType { get; set; }
    public int? MemoryCapacityGb { get; set; }
    public int? MaxMemoryCapacityGb { get; set; }
    public string? MotherboardFormFactor { get; set; }
    public string[] SupportedMotherboardFormFactors { get; set; } = [];
    public string[] SupportedSockets { get; set; } = [];

    public string? StorageInterface { get; set; }
    public string[] SupportedStorageInterfaces { get; set; } = [];
    public int? StorageCapacityGb { get; set; }

    public int? PowerDrawWatts { get; set; }
    public int? RecommendedPsuWatts { get; set; }
    public int? RatedPowerWatts { get; set; }
    public int? GpuLengthMm { get; set; }
    public int? MaxGpuLengthMm { get; set; }
    public int? CoolerHeightMm { get; set; }
    public int? MaxCoolerHeightMm { get; set; }
}
