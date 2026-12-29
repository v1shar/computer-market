namespace computer_market.Domain;

public static class CatalogAlgorithms
{
    public static IReadOnlyList<Component> SortByPrice(IEnumerable<Component> components)
    {
        var items = components.ToArray();
        var buffer = new Component[items.Length];
        Sort(0, items.Length);
        return items;

        void Sort(int start, int end)
        {
            if (end - start < 2)
                return;

            int middle = start + (end - start) / 2;
            Sort(start, middle);
            Sort(middle, end);

            int left = start;
            int right = middle;
            for (int i = start; i < end; i++)
            {
                if (right == end || (left < middle && items[left].Price <= items[right].Price))
                    buffer[i] = items[left++];
                else
                    buffer[i] = items[right++];
            }

            Array.Copy(buffer, start, items, start, end - start);
        }
    }
    public static IReadOnlyList<Component> FindInPriceRange(
        IReadOnlyList<Component> sorted, decimal minimum, decimal maximum)
    {
        if (minimum > maximum)
            return [];

        int start = FindBoundary(minimum, includeEqual: false);
        int end = FindBoundary(maximum, includeEqual: true);
        var matches = new Component[end - start];
        for (int i = start; i < end; i++)
            matches[i - start] = sorted[i];

        return matches;

        int FindBoundary(decimal price, bool includeEqual)
        {
            int left = 0;
            int right = sorted.Count;
            while (left < right)
            {
                int middle = left + (right - left) / 2;
                decimal current = sorted[middle].Price;
                if (current < price || (includeEqual && current == price))
                    left = middle + 1;
                else
                    right = middle;
            }

            return left;
        }
    }
}
