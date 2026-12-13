using System.Text.Json;
using DtraBackend.Contracts;
using DtraBackend.Serialization;

namespace DtraBackend.Data;

public static class SeedDataLoader
{
    private static string SeedPath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "Seed", fileName);

    public static async Task<List<ItemDto>> LoadItemsAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(SeedPath("items.json"), cancellationToken);
        return JsonSerializer.Deserialize<List<ItemDto>>(json, JsonDefaults.Storage) ?? [];
    }

    public static async Task<List<RecipeInput>> LoadRecipesAsync(CancellationToken cancellationToken)
    {
        var json = await File.ReadAllTextAsync(SeedPath("recipes.json"), cancellationToken);
        var file = JsonSerializer.Deserialize<RecipeSeedFile>(json, JsonDefaults.Storage);
        return file?.Recipes ?? [];
    }

    private sealed class RecipeSeedFile
    {
        public List<RecipeInput> Recipes { get; set; } = [];
    }
}
