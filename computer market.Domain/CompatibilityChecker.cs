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
                _ => null
            };
        }

        private static string? CheckCpuMotherboardCompatibility(Component cpu, Component motherboard)
        {
            if (string.IsNullOrWhiteSpace(cpu.Socket) || string.IsNullOrWhiteSpace(motherboard.Socket))
            {
                return null;
            }
            if (!string.Equals(cpu.Socket, motherboard.Socket, StringComparison.OrdinalIgnoreCase))
            {
                return $"Incompatible: CPU socket '{cpu.Socket}' does not match motherboard socket '{motherboard.Socket}'.";
            }
            return null;
        }

        private static string? CheckRamMotherboardCompatibility(Component ram, Component motherboard)
        {
            if (ram.MemoryType != null && motherboard.MemoryType != null)
            {
                if (ram.MemoryType != motherboard.MemoryType)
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
