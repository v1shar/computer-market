using computer_market.Domain;

namespace computer_market.Infrastructure;

public static partial class ProductCatalog
{
    private static readonly Dictionary<string, decimal> CatalogPrices = new(StringComparer.Ordinal)
    {
        ["Intel Core i3-12100"] = 18299m,
        ["AMD Ryzen 5 7600"] = 16399m,
        ["AMD Ryzen 5 5600G"] = 23899m,
        ["AMD Ryzen 7 9800X3D"] = 48799m,
        ["AMD Ryzen 7 7800X3D"] = 36499m,
        ["AMD Ryzen 9 7950X"] = 47999m,
        ["Intel Core i9-13900K"] = 47799m,
        ["ASRock Intel Arc A380 Challenger ITX OC 6GB"] = 19999m,
        ["ASRock Intel Arc B580 Challenger 12GB OC"] = 35799m,
        ["Kingston A400 SA400S37/240G"] = 5899m,
        ["DeepCool AG400"] = 1699m,
        ["MSI MAG A550BN"] = 3499m,
        ["DeepCool MATREXX 30"] = 3299m,
        ["ASUS PRIME A520M-K"] = 5499m,
        ["MSI PRO B760M-P DDR4"] = 9999m,
    };

    internal static bool TryGetCatalogPrice(string name, out decimal price) => CatalogPrices.TryGetValue(name, out price);

    private static IReadOnlyList<Component> ApplyCatalogPrices(IReadOnlyList<Component> products)
    {
        foreach (var part in products)
        {
            if (TryGetCatalogPrice(part.Name, out decimal price))
                part.Price = price;
        }

        return products;
    }
}
