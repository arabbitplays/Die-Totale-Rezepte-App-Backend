namespace DtraBackend.Contracts;

/// <summary>
/// Shape used by the item endpoints and by the <c>items.json</c> seed file.
/// </summary>
public sealed class ItemDto
{
    public string Name { get; set; } = "";
    public string UnitString { get; set; } = "COUNT";
    public double Amount { get; set; } = 1;
    public bool Fresh { get; set; } = true;
}
