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
                (ComponentCategory.Motherboard, ComponentCategory.Case) => CheckSupported(component1.MotherboardFormFactor, component2.SupportedMotherboardFormFactors, $"форм-фактор платы в корпусе «{component2.Name}»"),
                (ComponentCategory.Case, ComponentCategory.Motherboard) => CheckSupported(component2.MotherboardFormFactor, component1.SupportedMotherboardFormFactors, $"форм-фактор платы в корпусе «{component1.Name}»"),
                (ComponentCategory.GPU, ComponentCategory.Case) => CheckLimit(component1.GpuLengthMm, component2.MaxGpuLengthMm, "Длина видеокарты"),
                (ComponentCategory.Case, ComponentCategory.GPU) => CheckLimit(component2.GpuLengthMm, component1.MaxGpuLengthMm, "Длина видеокарты"),
                (ComponentCategory.CpuCooler, ComponentCategory.Case) => CheckLimit(component1.CoolerHeightMm, component2.MaxCoolerHeightMm, "Высота кулера"),
                (ComponentCategory.Case, ComponentCategory.CpuCooler) => CheckLimit(component2.CoolerHeightMm, component1.MaxCoolerHeightMm, "Высота кулера"),
                (ComponentCategory.CPU, ComponentCategory.CpuCooler) => CheckCoolerSocket(component1, component2),
                (ComponentCategory.CpuCooler, ComponentCategory.CPU) => CheckCoolerSocket(component2, component1),
                (ComponentCategory.Storage, ComponentCategory.Motherboard) => CheckSupported(component1.StorageInterface, component2.SupportedStorageInterfaces, "интерфейс накопителя"),
                (ComponentCategory.Motherboard, ComponentCategory.Storage) => CheckSupported(component2.StorageInterface, component1.SupportedStorageInterfaces, "интерфейс накопителя"),
                _ => null
            };
        }

        private static string? CheckSupported(string? value, string[] supported, string label)
        {
            if (string.IsNullOrWhiteSpace(value) || supported.Length == 0)
                return $"Не указаны данные для проверки: {label}.";

            return supported.Any(item => string.Equals(item.Trim(), value.Trim(), StringComparison.OrdinalIgnoreCase))
                ? null
                : $"Не поддерживается {label}: {value}.";
        }

        private static string? CheckCoolerSocket(Component cpu, Component cooler)
        {
            if (string.IsNullOrWhiteSpace(cpu.Socket) || cooler.SupportedSockets.Length == 0)
                return "Не указан сокет процессора или список креплений кулера.";

            return cooler.SupportedSockets.Any(socket => SocketEquals(cpu.Socket, socket)) ? null
                : $"Кулер «{cooler.Name}» не поддерживает сокет {cpu.Socket}. Поддерживает: {string.Join(", ", cooler.SupportedSockets)}.";
        }

        private static bool SocketEquals(string first, string second)
        {
            static string Normalize(string value) => string.Concat(value.Where(character => !char.IsWhiteSpace(character)));
            return string.Equals(Normalize(first), Normalize(second), StringComparison.OrdinalIgnoreCase);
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
            if (!SocketEquals(cpu.Socket, motherboard.Socket))
            {
                return $"Сокет процессора {cpu.Socket} не совпадает с сокетом платы {motherboard.Socket}.";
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
                if (!string.Equals(ram.MemoryType.Trim(), motherboard.MemoryType.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return $"Установлена память {ram.MemoryType}, а материнская плата поддерживает {motherboard.MemoryType}.";
                }
            }
            if (ram.MemoryCapacityGb.HasValue && motherboard.MaxMemoryCapacityGb.HasValue)
            {
                if (ram.MemoryCapacityGb > motherboard.MaxMemoryCapacityGb)
                {
                    return $"Объём памяти {ram.MemoryCapacityGb} ГБ превышает лимит платы {motherboard.MaxMemoryCapacityGb} ГБ.";
                }
            }
            return null;
        }
    }
}
