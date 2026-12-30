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

                long calculated = (long)Math.Ceiling(totalPowerDraw * 1.25m);
                int recommended = _components.GetValueOrDefault(ComponentCategory.GPU)?.RecommendedPsuWatts ?? 0;
                return Math.Max(calculated, recommended);
            }
        }

        public void RemoveComponent(ComponentCategory category) => _components.Remove(category);

        public void SetComponent(Component component)
        {
            _components[component.Category] = component;
        }

        public string? GetReplacementConflict(Component replacement)
        {
            var candidate = new PCbuild();
            foreach (var other in _components.Values)
            {
                if (other.Category == replacement.Category)
                    continue;

                string? conflict = CompatibilityChecker.CheckCompatibility(other, replacement);
                if (conflict is not null)
                    return conflict;

                candidate.SetComponent(other);
            }

            candidate.SetComponent(replacement);
            if (replacement.Category == ComponentCategory.CPU && !replacement.HasIntegratedGraphics &&
                !candidate._components.ContainsKey(ComponentCategory.GPU))
                return "Для этого процессора нужна отдельная видеокарта.";

            if (replacement.Category == ComponentCategory.PowerSupply && replacement.RatedPowerWatts is not > 0)
                return "Не указана номинальная мощность блока питания.";

            // При замене можно исправлять уже существующие конфликты по одному.
            if (candidate._components.GetValueOrDefault(ComponentCategory.PowerSupply)?.RatedPowerWatts is int available &&
                candidate.RequiredPowerWatts is long required && required > available &&
                (replacement.Category == ComponentCategory.PowerSupply || RequiredPowerWatts is not long previous || required > previous))
            {
                return $"Требуется {required} Вт, выбран блок питания на {available} Вт.";
            }

            return null;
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

            if (_components.TryGetValue(ComponentCategory.CPU, out var cpu) &&
                !cpu.HasIntegratedGraphics && !_components.ContainsKey(ComponentCategory.GPU))
            {
                if (_components.ContainsKey(ComponentCategory.PowerSupply))
                    compatibilityIssues.Add("Для этого процессора нужна отдельная видеокарта.");
            }

            return compatibilityIssues;
        }
    }
}
