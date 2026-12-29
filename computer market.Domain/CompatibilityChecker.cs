using System;
using System.Collections.Generic;
using System.Text;

namespace computer_market.Domain
{
    public class CompatibilityChecker
    {
        public static string? CheckCompatibility(Component component1, Component component2)
        {
            return (component1.Category, component2.Category) switch
            {
                (ComponentCategory.CPU, ComponentCategory.Motherboard) => CheckCpuMotherboardCompatibility(component1, component2),
                (ComponentCategory.Motherboard, ComponentCategory.CPU) => CheckCpuMotherboardCompatibility(component2, component1),
                (ComponentCategory.RAM, ComponentCategory.Motherboard) => CheckRamMotherboardCompatibility(component1, component2),
                (ComponentCategory.Motherboard, ComponentCategory.RAM) => CheckRamMotherboardCompatibility(component2, component1),
                (ComponentCategory.Motherboard, ComponentCategory.Case) => CheckSupported(component1.MotherboardFormFactor, component2.SupportedMotherboardFormFactors, "форм-фактор платы"),
                (ComponentCategory.Case, ComponentCategory.Motherboard) => CheckSupported(component2.MotherboardFormFactor, component1.SupportedMotherboardFormFactors, "форм-фактор платы"),
                (ComponentCategory.GPU, ComponentCategory.Case) => CheckLimit(component1.GpuLengthMm, component2.MaxGpuLengthMm, "Длина видеокарты"),
                (ComponentCategory.Case, ComponentCategory.GPU) => CheckLimit(component2.GpuLengthMm, component1.MaxGpuLengthMm, "Длина видеокарты"),
                (ComponentCategory.CpuCooler, ComponentCategory.Case) => CheckLimit(component1.CoolerHeightMm, component2.MaxCoolerHeightMm, "Высота кулера"),
                (ComponentCategory.Case, ComponentCategory.CpuCooler) => CheckLimit(component2.CoolerHeightMm, component1.MaxCoolerHeightMm, "Высота кулера"),
                (ComponentCategory.CPU, ComponentCategory.CpuCooler) => CheckSupported(component1.Socket, component2.SupportedSockets, "сокет процессора"),
                (ComponentCategory.CpuCooler, ComponentCategory.CPU) => CheckSupported(component2.Socket, component1.SupportedSockets, "сокет процессора"),
                (ComponentCategory.Storage, ComponentCategory.Motherboard) => CheckSupported(component1.StorageInterface, component2.SupportedStorageInterfaces, "интерфейс накопителя"),
                (ComponentCategory.Motherboard, ComponentCategory.Storage) => CheckSupported(component2.StorageInterface, component1.SupportedStorageInterfaces, "интерфейс накопителя"),
                _ => null
            };
        }

        private static string? CheckSupported(string? value, string[] supported, string label)
        {
            if (string.IsNullOrWhiteSpace(value) || supported.Length == 0)
                return $"Не указаны данные для проверки: {label}.";

            return supported.Contains(value, StringComparer.OrdinalIgnoreCase)
                ? null
                : $"Не поддерживается {label}: {value}.";
        }

        private static string? CheckLimit(int? value, int? limit, string label)
        {
            if (value is not > 0 || limit is not > 0)
                return $"Не указаны размеры для проверки: {label.ToLowerInvariant()}.";

            return value > limit ? $"{label}: {value} мм при лимите {limit} мм." : null;
        }

        private static string? CheckCpuMotherboardCompatibility(Component cpu, Component motherboard)
        {
            if (string.IsNullOrWhiteSpace(cpu.Socket) || string.IsNullOrWhiteSpace(motherboard.Socket))
            {
                return "Не указан сокет процессора или платы.";
            }
            if (!string.Equals(cpu.Socket, motherboard.Socket, StringComparison.OrdinalIgnoreCase))
            {
                return $"Incompatible: CPU socket '{cpu.Socket}' does not match motherboard socket '{motherboard.Socket}'.";
            }
            return null;
        }

        private static string? CheckRamMotherboardCompatibility(Component ram, Component motherboard)
        {
            if (string.IsNullOrWhiteSpace(ram.MemoryType) || string.IsNullOrWhiteSpace(motherboard.MemoryType))
                return "Не указан тип памяти комплекта или платы.";

            if (ram.MemoryCapacityGb is not > 0 || motherboard.MaxMemoryCapacityGb is not > 0)
                return "Не указан объём памяти комплекта или лимит платы.";

            if (ram.MemoryType != null && motherboard.MemoryType != null)
            {
                if (!string.Equals(ram.MemoryType, motherboard.MemoryType, StringComparison.OrdinalIgnoreCase))
                {
                    return $"Incompatible: RAM type '{ram.MemoryType}' is not supported by the motherboard.";
                }
            }
            if (ram.MemoryCapacityGb.HasValue && motherboard.MaxMemoryCapacityGb.HasValue)
            {
                if (ram.MemoryCapacityGb > motherboard.MaxMemoryCapacityGb)
                {
                    return $"Incompatible: RAM capacity '{ram.MemoryCapacityGb}GB' exceeds the motherboard's maximum supported capacity of '{motherboard.MaxMemoryCapacityGb}GB'.";
                }
            }
            return null;
        }
    }
}
