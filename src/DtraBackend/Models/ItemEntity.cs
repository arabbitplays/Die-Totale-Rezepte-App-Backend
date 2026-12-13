namespace DtraBackend.Models;

public sealed class ItemEntity
{
    public string Name { get; set; } = "";
    public string DefaultUnit { get; set; } = "";
    public double DefaultAmount { get; set; }
    public bool Fresh { get; set; } = true;
}
