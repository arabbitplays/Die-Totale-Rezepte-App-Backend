using System.Globalization;
using System.Text;
using DtraBackend.Models;

namespace DtraBackend.Services;

/// <summary>
/// Re-implements the old <c>RecipeLoader.resolveItemReferences</c> behaviour. A line such as
/// <c>"Tray 1: __Paprika__ in Streifen"</c> becomes <c>"Tray 1: 3.0 Paprika in Streifen"</c>.
/// </summary>
public static class RecipeTextResolver
{
    public static List<string> ResolveItemReferences(
        IEnumerable<string>? lines,
        IReadOnlyList<StoredIngredient> ingredients,
        Action<string>? onError = null)
    {
        var result = new List<string>();
        if (lines is null)
        {
            return result;
        }

        foreach (var line in lines)
        {
            var parts = SplitLikeJava(line ?? "");
            var text = new StringBuilder(parts.Length > 0 ? parts[0] : "");

            for (var index = 1; index < parts.Length; index += 2)
            {
                try
                {
                    text.Append(GetIngredientString(ingredients, parts[index]));
                }
                catch (RecipeValidationException exception)
                {
                    onError?.Invoke(exception.Message);
                }

                if (index + 1 < parts.Length)
                {
                    text.Append(parts[index + 1]);
                }
            }

            result.Add(text.ToString());
        }

        return result;
    }

    /// <summary>
    /// Matches Java's <c>String.split("__")</c> closely enough for the recipe format.
    /// </summary>
    private static string[] SplitLikeJava(string line)
    {
        var parts = line.Split("__", StringSplitOptions.None);
        if (parts.Length <= 1)
        {
            return parts;
        }

        var length = parts.Length;
        while (length > 1 && parts[length - 1].Length == 0)
        {
            length--;
        }

        return length == parts.Length ? parts : parts[..length];
    }

    private static string GetIngredientString(
        IReadOnlyList<StoredIngredient> ingredients,
        string name)
    {
        foreach (var ingredient in ingredients)
        {
            if (!string.Equals(ingredient.Item.Name, name, StringComparison.Ordinal))
            {
                continue;
            }

            var amount = FormatJavaFloat(ingredient.Amount);
            return string.IsNullOrEmpty(ingredient.Unit)
                ? $"{amount} {name}"
                : $"{amount} {ingredient.Unit} {name}";
        }

        throw new RecipeValidationException(
            $"Ingredient {name} not found in list of ingredients!");
    }

    /// <summary>
    /// Java's <c>Float.toString</c> always includes a decimal point for whole numbers
    /// (for example <c>"3.0"</c>), which the old API exposed in generated step text.
    /// </summary>
    public static string FormatJavaFloat(double amount)
    {
        var text = ((float)amount).ToString("R", CultureInfo.InvariantCulture);
        if (!text.Contains('.') && !text.Contains('E') && !text.Contains('e'))
        {
            text += ".0";
        }

        return text.Replace('e', 'E');
    }
}
