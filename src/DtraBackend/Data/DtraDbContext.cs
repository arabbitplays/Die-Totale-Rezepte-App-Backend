using System.Text.Json;
using DtraBackend.Models;
using DtraBackend.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DtraBackend.Data;

public sealed class DtraDbContext(DbContextOptions<DtraDbContext> options) : DbContext(options)
{
    public DbSet<ItemEntity> Items => Set<ItemEntity>();
    public DbSet<RecipeEntity> Recipes => Set<RecipeEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var ingredientConverter = new ValueConverter<List<StoredIngredient>, string>(
            value => JsonSerializer.Serialize(value, JsonDefaults.Storage),
            value => JsonSerializer.Deserialize<List<StoredIngredient>>(value, JsonDefaults.Storage)
                     ?? new List<StoredIngredient>());

        var stringListConverter = new ValueConverter<List<string>, string>(
            value => JsonSerializer.Serialize(value, JsonDefaults.Storage),
            value => JsonSerializer.Deserialize<List<string>>(value, JsonDefaults.Storage)
                     ?? new List<string>());

        modelBuilder.Entity<ItemEntity>(entity =>
        {
            entity.ToTable("items");
            entity.HasKey(item => item.Name);

            entity.Property(item => item.Name)
                .HasColumnName("name")
                .HasColumnType("text");

            entity.Property(item => item.DefaultUnit)
                .HasColumnName("default_unit")
                .HasColumnType("text")
                .IsRequired();

            entity.Property(item => item.DefaultAmount)
                .HasColumnName("default_amount")
                .HasColumnType("double precision");

            entity.Property(item => item.Fresh)
                .HasColumnName("fresh");
        });

        modelBuilder.Entity<RecipeEntity>(entity =>
        {
            entity.ToTable("recipes");
            entity.HasKey(recipe => recipe.Name);

            entity.Property(recipe => recipe.Name)
                .HasColumnName("name")
                .HasColumnType("text");

            entity.Property(recipe => recipe.Ingredients)
                .HasColumnName("ingredients")
                .HasColumnType("jsonb")
                .HasConversion(ingredientConverter)
                .IsRequired();

            entity.Property(recipe => recipe.Prep)
                .HasColumnName("prep")
                .HasColumnType("jsonb")
                .HasConversion(stringListConverter)
                .IsRequired();

            entity.Property(recipe => recipe.Process)
                .HasColumnName("process")
                .HasColumnType("jsonb")
                .HasConversion(stringListConverter)
                .IsRequired();

            entity.Property(recipe => recipe.Notes)
                .HasColumnName("notes")
                .HasColumnType("jsonb")
                .HasConversion(stringListConverter)
                .IsRequired();
        });
    }
}
