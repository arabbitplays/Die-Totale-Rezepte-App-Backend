using DtraBackend.Contracts;
using DtraBackend.Data;
using DtraBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace DtraBackend.Services;

public sealed class RecipeService(DtraDbContext db, ILogger<RecipeService> logger)
{
    public async Task<List<string>> GetAllNamesAsync(CancellationToken cancellationToken)
    {
        return await db.Recipes
            .AsNoTracking()
            .OrderBy(recipe => recipe.Name)
            .Select(recipe => recipe.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<RecipeEntity?> GetByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await db.Recipes
            .AsNoTracking()
            .FirstOrDefaultAsync(recipe => recipe.Name == name, cancellationToken);
    }

    public async Task<RecipeEntity> BuildEntityAsync(
        RecipeInput input,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
        {
            throw new RecipeValidationException("Recipe name must not be empty");
        }

        var ingredientInputs = input.Ingredients ?? [];
        var names = ingredientInputs
            .Select(ingredient => ingredient.Name)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var items = await db.Items
            .AsNoTracking()
            .Where(item => names.Contains(item.Name))
            .ToDictionaryAsync(item => item.Name, StringComparer.Ordinal, cancellationToken);

        var ingredients = new List<StoredIngredient>(ingredientInputs.Count);
        foreach (var ingredientInput in ingredientInputs)
        {
            if (!items.TryGetValue(ingredientInput.Name, out var item))
            {
                throw new RecipeValidationException(
                    $"Item {ingredientInput.Name} is not existing");
            }

            ingredients.Add(new StoredIngredient
            {
                Item = new ItemSnapshot
                {
                    Name = item.Name,
                    DefaultUnit = item.DefaultUnit,
                    DefaultAmount = item.DefaultAmount,
                    Fresh = item.Fresh
                },
                Amount = ingredientInput.Amount,
                Unit = ingredientInput.Unit ?? item.DefaultUnit
            });
        }

        var prep = RecipeTextResolver.ResolveItemReferences(
            input.Prep,
            ingredients,
            message => logger.LogWarning("{Message}", message));

        var process = RecipeTextResolver.ResolveItemReferences(
            input.Process,
            ingredients,
            message => logger.LogWarning("{Message}", message));

        return new RecipeEntity
        {
            Name = input.Name,
            Ingredients = ingredients,
            Prep = prep,
            Process = process,
            Notes = input.Notes?.ToList() ?? []
        };
    }

    public async Task UpsertAsync(RecipeEntity recipe, CancellationToken cancellationToken)
    {
        var existing = await db.Recipes.FindAsync([recipe.Name], cancellationToken);

        if (existing is null)
        {
            db.Recipes.Add(recipe);
        }
        else
        {
            existing.Ingredients = recipe.Ingredients;
            existing.Prep = recipe.Prep;
            existing.Process = recipe.Process;
            existing.Notes = recipe.Notes;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(string name, CancellationToken cancellationToken)
    {
        var recipe = await db.Recipes.FindAsync([name], cancellationToken);
        if (recipe is null)
        {
            return false;
        }

        db.Recipes.Remove(recipe);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public static RecipeDto ToDto(RecipeEntity recipe) => new()
    {
        Name = recipe.Name,
        Ingredients = recipe.Ingredients.Select(ingredient => new IngredientDto
        {
            Item = new ItemSnapshotDto
            {
                Name = ingredient.Item.Name,
                DefaultUnit = ingredient.Item.DefaultUnit,
                DefaultAmount = ingredient.Item.DefaultAmount,
                Fresh = ingredient.Item.Fresh
            },
            Amount = ingredient.Amount,
            Unit = ingredient.Unit
        }).ToList(),
        Prep = recipe.Prep.ToList(),
        Process = recipe.Process.ToList(),
        Notes = recipe.Notes.ToList()
    };
}
