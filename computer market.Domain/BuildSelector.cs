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
        IReadOnlyList<Component> catalog, decimal budget,
        BuildProfile profile = BuildProfile.Balanced, Component? requiredCpu = null)
    {
        var byCategory = catalog
            .Where(part => part.Category != ComponentCategory.CPU || requiredCpu is null || part == requiredCpu)
            .ToLookup(part => part.Category);
        var options = Categories.Select(category => byCategory[category]
            .Select(part => (Part: part, Score: Score(part, profile)))
            .OrderByDescending(entry => entry.Score)
            .ThenBy(entry => entry.Part.Price)
            .ToArray()).ToArray();

        var minRemainingPrice = new decimal[Categories.Length + 1];
        var maxRemainingScore = new int[Categories.Length + 1];
        for (int i = Categories.Length - 1; i >= 0; i--)
        {
            bool optional = Categories[i] == ComponentCategory.GPU;
            if (options[i].Length == 0 && !optional)
                return null;

            // Для видеокарты допустима оценка без отдельной детали.
            minRemainingPrice[i] = minRemainingPrice[i + 1] +
                (optional ? 0m : options[i].Min(entry => entry.Part.Price));
            maxRemainingScore[i] = maxRemainingScore[i + 1] +
                (options[i].Length == 0 ? 0 : options[i][0].Score);
        }
        var selected = new List<Component>();

        PCbuild? bestBuild = null;
        int bestScore = 0;

        Search(0, 0m, 0);
        return bestBuild;

        void Search(int categoryIndex, decimal price, int score)
        {
            decimal lowestPossiblePrice = price + minRemainingPrice[categoryIndex];
            int highestPossibleScore = score + maxRemainingScore[categoryIndex];
            if (lowestPossiblePrice > budget ||
                (bestBuild is not null &&
                 (highestPossibleScore < bestScore ||
                  (highestPossibleScore == bestScore && lowestPossiblePrice >= bestBuild.TotalPrice))))
            {
                return;
            }

            if (categoryIndex == Categories.Length)
            {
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

            var category = Categories[categoryIndex];
            if (category == ComponentCategory.GPU &&
                selected.Any(part => part.Category == ComponentCategory.CPU && part.HasIntegratedGraphics))
            {
                Search(categoryIndex + 1, price, score);
            }

            foreach (var (part, partScore) in options[categoryIndex])
            {
                decimal nextPrice = price + part.Price;

                if (nextPrice > budget ||
                    selected.Any(existing =>
                        CompatibilityChecker.CheckCompatibility(existing, part) is not null))
                {
                    continue;
                }

                selected.Add(part);
                Search(categoryIndex + 1, nextPrice, score + partScore);
                selected.RemoveAt(selected.Count - 1);
            }
        }
    }

    public static int Score(Component part, BuildProfile profile)
    {
        int fallback = part.PerformanceScore ?? 0;
        int single = part.SingleCoreScore ?? fallback;
        int multi = part.MultiCoreScore ?? fallback;
        int gaming = part.GamingScore ?? fallback;
        int workload = part.WorkloadScore ?? fallback;

        return (profile, part.Category) switch
        {
            (BuildProfile.Gaming, ComponentCategory.CPU) => 35 * gaming,
            (BuildProfile.Gaming, ComponentCategory.GPU) => 65 * gaming,
            (BuildProfile.Office, ComponentCategory.CPU) => 65 * single,
            (BuildProfile.Office, ComponentCategory.RAM) => 35 * fallback,
            (BuildProfile.Programming or BuildProfile.Work, ComponentCategory.CPU) => 40 * single + 60 * multi,
            (BuildProfile.Editing, ComponentCategory.CPU) => 45 * multi,
            (BuildProfile.Editing, ComponentCategory.GPU) => 40 * workload,
            (BuildProfile.Editing, ComponentCategory.RAM) => 15 * fallback,
            (BuildProfile.Balanced, _) => fallback,
            _ => 0
        };
    }
}
