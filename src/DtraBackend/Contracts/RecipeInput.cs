namespace DtraBackend.Contracts;

/// <summary>
/// Recipe input. In contrast to <see cref="RecipeDto"/>, ingredients are flat here:
/// <c>{ "name": "Reis", "amount": "350.0", "unit": "g" }</c>. This mirrors the old
/// Spring backend, which looked up the item and stored a snapshot in the recipe.
/// </summary>
public sealed class RecipeInput
{
    public string Name { get; set; } = "";
    public List<IngredientInput> Ingredients { get; set; } = [];
    public List<string> Prep { get; set; } = [];
    public List<string> Process { get; set; } = [];
    public List<string> Notes { get; set; } = [];
}

public sealed class IngredientInput
{
    public string Name { get; set; } = "";
    public double Amount { get; set; }

    /// <summary>When omitted, the item's default unit is used.</summary>
    public string? Unit { get; set; }
}
