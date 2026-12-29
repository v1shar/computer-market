using System;
using System.Collections.Generic;
using System.Text;

namespace computer_market.Domain
{
    public class PCbuild
    {
        private readonly Dictionary<ComponentCategory, Component> _components = new();
        public IReadOnlyList<Component> Components => _components.Values.ToArray();
        public decimal TotalPrice => _components.Values.Sum(c => c.Price);

        public long? RequiredPowerWatts
        {
            get
            {
                long totalPowerDraw = 0;
                foreach (var component in _components.Values)
                {
                    if (component.Category is ComponentCategory.PowerSupply or ComponentCategory.Case)
                        continue;

                    if (component.PowerDrawWatts is not int watts || watts < 0)
                        return null;

                    totalPowerDraw += watts;
                }

                return (long)Math.Ceiling(totalPowerDraw * 1.25m);
            }
        }

        public void SetComponent(Component component)
        {
            _components[component.Category] = component;
        }

        public IReadOnlyList<string> GetCompatibility()
        {
            var compatibilityIssues = new List<string>();
            var components = _components.Values.ToList();

            for (int i = 0; i < components.Count; i++)
            {
                for (int j = i + 1; j < components.Count; j++)
                {
                    var issue = CompatibilityChecker.CheckCompatibility(components[i], components[j]);
                    if (issue != null)
                    {
                        compatibilityIssues.Add(issue);
                    }
                }
            }

            if (_components.TryGetValue(ComponentCategory.PowerSupply, out var powerSupply))
            {
                if (powerSupply.RatedPowerWatts is not int ratedWatts || ratedWatts <= 0)
                    compatibilityIssues.Add("Не указана номинальная мощность блока питания.");
                else if (RequiredPowerWatts is not long requiredWatts)
                    compatibilityIssues.Add("Нельзя рассчитать мощность блока питания: не указано корректное потребление одной или нескольких деталей.");
                else if (ratedWatts < requiredWatts)
                    compatibilityIssues.Add($"Требуется {requiredWatts} Вт, выбран блок питания на {ratedWatts} Вт.");
            }

            return compatibilityIssues;
        }
    }
}
