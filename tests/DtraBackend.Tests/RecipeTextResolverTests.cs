using DtraBackend.Models;
using DtraBackend.Services;

namespace DtraBackend.Tests;

public sealed class RecipeTextResolverTests
{
    private static readonly List<StoredIngredient> Ingredients =
    [
        new()
        {
            Item = new ItemSnapshot { Name = "Paprika" },
            Amount = 3,
            Unit = ""
        },
        new()
        {
            Item = new ItemSnapshot { Name = "Reis" },
            Amount = 350,
            Unit = "g"
        }
    ];

    [Fact]
    public void Resolves_placeholders_with_amount_unit_and_name()
    {
        var result = RecipeTextResolver.ResolveItemReferences(
            ["Tray 1: __Paprika__ in Streifen", "__Reis__ kochen"],
            Ingredients);

        Assert.Equal(
            ["Tray 1: 3.0 Paprika in Streifen", "350.0 g Reis kochen"],
            result);
    }

    [Fact]
    public void Leaves_lines_without_placeholders_untouched()
    {
        var result = RecipeTextResolver.ResolveItemReferences(
            ["Wasser aufsetzen", "Alles mischen"],
            Ingredients);

        Assert.Equal(["Wasser aufsetzen", "Alles mischen"], result);
    }

    [Fact]
    public void Reports_unknown_ingredient_and_omits_its_placeholder()
    {
        var errors = new List<string>();

        var result = RecipeTextResolver.ResolveItemReferences(
            ["Mit __Salz__ abschmecken"],
            Ingredients,
            errors.Add);

        Assert.Equal(["Mit  abschmecken"], result);
        Assert.Single(errors);
    }

    [Theory]
    [InlineData(1, "1.0")]
    [InlineData(3.5, "3.5")]
    [InlineData(0.25, "0.25")]
    [InlineData(-2, "-2.0")]
    public void Formats_amounts_like_java_float_tostring(double amount, string expected)
    {
        Assert.Equal(expected, RecipeTextResolver.FormatJavaFloat(amount));
    }
}
