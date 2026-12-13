namespace DtraBackend.Models;

/// <summary>
/// Recipe rows keep the ordered piece lists in <c>jsonb</c> columns. Ingredient
/// item snapshots are embedded as JSON too, just like the old MongoDB documents.
/// </summary>
public sealed class RecipeEntity
{
    public string Name { get; set; } = "";
    public List<StoredIngredient> Ingredients { get; set; } = [];
    public List<string> Prep { get; set; } = [];
    public List<string> Process { get; set; } = [];
    public List<string> Notes { get; set; } = [];
}

public sealed class StoredIngredient
{
    public ItemSnapshot Item { get; set; } = new();
    public double Amount { get; set; }
    public string Unit { get; set; } = "";
}

public sealed class ItemSnapshot
{
    public string Name { get; set; } = "";
    public string DefaultUnit { get; set; } = "";
    public double DefaultAmount { get; set; }
    public bool Fresh { get; set; }
}
