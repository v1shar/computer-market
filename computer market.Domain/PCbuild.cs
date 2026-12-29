using System;
using System.Collections.Generic;
using System.Text;

namespace computer_market.Domain
{
    public class PCbuild
    {
        private readonly Dictionary<ComponentCategory, Component> _components = new();
        public decimal TotalPrice => _components.Values.Sum(c => c.Price);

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

            return compatibilityIssues;
        }
    }
}
