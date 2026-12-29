using computer_market.Domain;
using Xunit;

namespace computer_market.Tests
{
    public class CompCheckTest
    {
        [Theory]
        [InlineData("LGA1200", true)]
        [InlineData("AM4", false)]
        public void CheckCpuMotherboardCompatibility_ReturnsExpectedResult(string cpuSocket, bool expected)
        {
            var cpu = new Component
            {
                Category = ComponentCategory.CPU,
                Socket = cpuSocket
            };

            var motherboard = new Component
            {
                Category = ComponentCategory.Motherboard,
                Socket = "LGA1200"
            };

            Assert.Equal(expected, CompatibilityChecker.CheckCompatibility(cpu, motherboard) == null);
            Assert.Equal(expected, CompatibilityChecker.CheckCompatibility(motherboard, cpu) == null);
        }

        [Theory]
        [InlineData("DDR4", 16, false)]
        [InlineData("DDR5", 32, false)]
        [InlineData("DDR4", 64, false)]
        public void CheckRamMotherboardCompatibility_ReturnsExpectedResult(string ramMemoryType, int ramCapacity, bool expected)
        {
            var ram = new Component
            {
                Category = ComponentCategory.RAM,
                MemoryType = ramMemoryType,
                MemoryCapacityGb = ramCapacity
            };

            var motherboard = new Component
            {
                Category = ComponentCategory.Motherboard,
                MemoryType = "DDR5",
                MaxMemoryCapacityGb = 16
            };

            Assert.Equal(expected, CompatibilityChecker.CheckCompatibility(ram, motherboard) == null);
            Assert.Equal(expected, CompatibilityChecker.CheckCompatibility(motherboard, ram) == null);
        }

        [Fact]
        public void CheckCompatibility_ReturnsNullForUnrelatedComponents()
        {
            var build = new PCbuild();

            build.SetComponent(new Component { Category = ComponentCategory.CPU, Price = 10000 });
            build.SetComponent(new Component { Category = ComponentCategory.Motherboard, Price = 8000 });
            Assert.Equal(18000, build.TotalPrice);
            build.SetComponent(new Component { Category = ComponentCategory.Motherboard, Price = 6000 });
            Assert.Equal(16000, build.TotalPrice);
        }

        [Fact]
        public void CheckGetCompatibility()
        {
            var build = new PCbuild();

            build.SetComponent(new Component { Category = ComponentCategory.CPU, Socket = "LGA1200" });
            build.SetComponent(new Component { Category = ComponentCategory.Motherboard, Socket = "LGA1200", MemoryType = "DDR4", MaxMemoryCapacityGb = 16 });
            build.SetComponent(new Component { Category = ComponentCategory.RAM, MemoryType = "DDR4", MemoryCapacityGb = 8 });

            Assert.Empty(build.GetCompatibility());

            build.SetComponent(new Component { Category = ComponentCategory.RAM, MemoryType = "DDR5", MemoryCapacityGb = 32 });

            Assert.Single(build.GetCompatibility());
        }
    }
}