using DtraBackend.Services;

namespace DtraBackend.Tests;

public sealed class ShoppingListTests
{
    [Fact]
    public void Add_accumulates_amounts_for_the_same_item()
    {
        var list = new ShoppingList();

        list.Add([new ShoppingListEntry("Reis", 200)]);
        list.Add([new ShoppingListEntry("Reis", 150), new ShoppingListEntry("Paprika", 2)]);

        var entries = list.GetEntries();
        Assert.Contains(entries, entry => entry.Name == "Reis" && entry.Amount == 350);
        Assert.Contains(entries, entry => entry.Name == "Paprika" && entry.Amount == 2);
    }

    [Fact]
    public void Remove_decrements_and_deletes_non_positive_entries()
    {
        var list = new ShoppingList();
        list.Add([new ShoppingListEntry("Reis", 200), new ShoppingListEntry("Paprika", 2)]);

        list.Remove([new ShoppingListEntry("Reis", 50), new ShoppingListEntry("Paprika", 5)]);

        var entries = list.GetEntries();
        Assert.Contains(entries, entry => entry.Name == "Reis" && entry.Amount == 150);
        Assert.DoesNotContain(entries, entry => entry.Name == "Paprika");
    }
}
