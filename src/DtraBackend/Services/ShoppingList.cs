namespace DtraBackend.Services;

/// <summary>
/// The old backend kept the shopping list in memory. It is intentionally not stored in
/// PostgreSQL so its lifecycle stays the same as before (cleared on restart).
/// </summary>
public sealed class ShoppingList
{
    private readonly Lock _gate = new();
    private readonly Dictionary<string, double> _amounts = new(StringComparer.Ordinal);

    public void Add(IEnumerable<ShoppingListEntry> entries)
    {
        lock (_gate)
        {
            foreach (var entry in entries)
            {
                if (_amounts.TryGetValue(entry.Name, out var current))
                {
                    _amounts[entry.Name] = current + entry.Amount;
                }
                else
                {
                    _amounts[entry.Name] = entry.Amount;
                }
            }
        }
    }

    public void Remove(IEnumerable<ShoppingListEntry> entries)
    {
        lock (_gate)
        {
            foreach (var entry in entries)
            {
                if (!_amounts.TryGetValue(entry.Name, out var current))
                {
                    continue;
                }

                var remaining = current - entry.Amount;
                if (remaining <= 0)
                {
                    _amounts.Remove(entry.Name);
                }
                else
                {
                    _amounts[entry.Name] = remaining;
                }
            }
        }
    }

    public IReadOnlyList<ShoppingListEntry> GetEntries()
    {
        lock (_gate)
        {
            return _amounts
                .Select(pair => new ShoppingListEntry(pair.Key, pair.Value))
                .ToList();
        }
    }
}

public sealed record ShoppingListEntry(string Name, double Amount);
