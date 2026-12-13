namespace DtraBackend.Contracts;

/// <summary>
/// Input used by the shopping-list endpoints. The Angular client only sends
/// <c>name</c> and <c>amount</c> here.
/// </summary>
public sealed class ShoppingListEntryInput
{
    public string Name { get; set; } = "";
    public double Amount { get; set; } = 1;
}
