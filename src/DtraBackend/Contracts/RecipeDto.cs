namespace DtraBackend.Contracts;

/// <summary>
/// The recipe document as it is stored in PostgreSQL JSON columns and returned by the API.
/// </summary>
public sealed class RecipeDto
{
    public string Name { get; init; } = "";
    public List<IngredientDto> Ingredients { get; init; } = [];
    public List<string> Prep { get; init; } = [];
    public List<string> Process { get; init; } = [];
    public List<string> Notes { get; init; } = [];
}

public sealed class IngredientDto
{
    public ItemSnapshotDto Item { get; init; } = new();
    public double Amount { get; init; }
    public string Unit { get; init; } = "";
}

public sealed class ItemSnapshotDto
{
    public string Name { get; init; } = "";
    public string DefaultUnit { get; init; } = "";
    public double DefaultAmount { get; init; }
    public bool Fresh { get; init; }
}
