using DtraBackend.Contracts;
using DtraBackend.Data;
using DtraBackend.Models;
using DtraBackend.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace DtraBackend.Tests;

public sealed class RecipeServiceTests
{
    private static DtraDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<DtraDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new DtraDbContext(options);
    }

    [Fact]
    public async Task Builds_recipe_with_item_snapshots_and_resolved_text()
    {
        await using var db = CreateDbContext();
        db.Items.Add(new ItemEntity
        {
            Name = "Reis",
            DefaultUnit = "g",
            DefaultAmount = 500,
            Fresh = false
        });
        await db.SaveChangesAsync();

        var service = new RecipeService(db, NullLogger<RecipeService>.Instance);
        var entity = await service.BuildEntityAsync(
            new RecipeInput
            {
                Name = "Reisgericht",
                Ingredients =
                [
                    new IngredientInput { Name = "Reis", Amount = 250 }
                ],
                Prep = ["__Reis__ waschen"],
                Process = ["__Reis__ kochen"],
                Notes = ["Lecker"]
            },
            CancellationToken.None);

        Assert.Equal("g", entity.Ingredients[0].Unit);
        Assert.Equal(500, entity.Ingredients[0].Item.DefaultAmount);
        Assert.Equal(["250.0 g Reis waschen"], entity.Prep);
        Assert.Equal(["250.0 g Reis kochen"], entity.Process);

        await service.UpsertAsync(entity, CancellationToken.None);

        var loaded = await service.GetByNameAsync("Reisgericht", CancellationToken.None);
        Assert.NotNull(loaded);
        Assert.Equal("Reis", loaded.Ingredients[0].Item.Name);
    }

    [Fact]
    public async Task Rejects_unknown_ingredient()
    {
        await using var db = CreateDbContext();
        var service = new RecipeService(db, NullLogger<RecipeService>.Instance);

        var exception = await Assert.ThrowsAsync<RecipeValidationException>(() =>
            service.BuildEntityAsync(
                new RecipeInput
                {
                    Name = "Test",
                    Ingredients = [new IngredientInput { Name = "Unbekannt", Amount = 1 }]
                },
                CancellationToken.None));

        Assert.Contains("Unbekannt", exception.Message);
    }
}
