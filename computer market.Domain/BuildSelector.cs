using System;
using System.Collections.Generic;
using System.Text;

namespace computer_market.Domain;

public static class BuildSelector
{
    private static readonly ComponentCategory[] Categories =
    [
        ComponentCategory.CPU,
        ComponentCategory.Motherboard,
        ComponentCategory.RAM,
        ComponentCategory.GPU,
        ComponentCategory.Storage,
        ComponentCategory.Case,
        ComponentCategory.CpuCooler,
        ComponentCategory.PowerSupply
    ];

    public static PCbuild? FindBest(
        IReadOnlyList<Component> catalog, decimal budget, BuildProfile profile = BuildProfile.Balanced)
    {
        var byCategory = catalog.ToLookup(part => part.Category);
        var selected = new List<Component>();

        PCbuild? bestBuild = null;
        int bestScore = 0;

        Search(0, 0m, 0);
        return bestBuild;

        void Search(int categoryIndex, decimal price, int score)
        {
            if (categoryIndex == Categories.Length)
            {
                if (bestBuild is not null &&
                    (score < bestScore ||
                     (score == bestScore && price >= bestBuild.TotalPrice)))
                {
                    return;
                }

                var candidate = new PCbuild();
                foreach (var part in selected)
                {
                    candidate.SetComponent(part);
                }

                if (candidate.GetCompatibility().Count == 0)
                {
                    bestBuild = candidate;
                    bestScore = score;
                }

                return;
            }

            foreach (var part in byCategory[Categories[categoryIndex]])
            {
                decimal nextPrice = price + part.Price;

                if (nextPrice > budget ||
                    selected.Any(existing =>
                        CompatibilityChecker.CheckCompatibility(existing, part) is not null))
                {
                    continue;
                }

                selected.Add(part);
                Search(categoryIndex + 1, nextPrice, score + Score(part, profile));
                selected.RemoveAt(selected.Count - 1);
            }
        }
    }

    private static int Score(Component part, BuildProfile profile)
    {
        int weight = (profile, part.Category) switch
        {
            (BuildProfile.Gaming, ComponentCategory.GPU) => 4,
            (BuildProfile.Gaming, ComponentCategory.CPU) => 2,
            (BuildProfile.Work, ComponentCategory.CPU) => 4,
            (BuildProfile.Work, ComponentCategory.RAM or ComponentCategory.Storage) => 2,
            _ => 1
        };
        return (part.PerformanceScore ?? 0) * weight;
    }

}