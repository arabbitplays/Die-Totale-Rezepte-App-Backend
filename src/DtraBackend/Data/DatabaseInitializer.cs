using DtraBackend.Models;
using DtraBackend.Services;
using Microsoft.EntityFrameworkCore;

namespace DtraBackend.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<DtraDbContext>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        logger.LogInformation("Applying database migrations");
        await db.Database.MigrateAsync(cancellationToken);

        if (!configuration.GetValue("SeedData:Enabled", true))
        {
            return;
        }

        if (!await db.Items.AnyAsync(cancellationToken))
        {
            var seedItems = await SeedDataLoader.LoadItemsAsync(cancellationToken);
            db.Items.AddRange(seedItems.Select(item => new ItemEntity
            {
                Name = item.Name,
                DefaultUnit = item.UnitString,
                DefaultAmount = item.Amount,
                Fresh = item.Fresh
            }));

            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded {Count} items", seedItems.Count);
        }

        if (!await db.Recipes.AnyAsync(cancellationToken))
        {
            var recipeService = scope.ServiceProvider.GetRequiredService<RecipeService>();
            var seedRecipes = await SeedDataLoader.LoadRecipesAsync(cancellationToken);
            var seeded = 0;

            foreach (var seedRecipe in seedRecipes)
            {
                try
                {
                    db.Recipes.Add(await recipeService.BuildEntityAsync(seedRecipe, cancellationToken));
                    seeded++;
                }
                catch (RecipeValidationException exception)
                {
                    logger.LogWarning(
                        "Skipping seed recipe {Recipe}: {Message}",
                        seedRecipe.Name,
                        exception.Message);
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Seeded {Count} recipes", seeded);
        }
    }
}
