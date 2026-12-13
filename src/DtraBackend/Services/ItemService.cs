using DtraBackend.Contracts;
using DtraBackend.Data;
using DtraBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace DtraBackend.Services;

public sealed class ItemService(DtraDbContext db)
{
    public async Task<List<ItemDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var items = await db.Items
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .ToListAsync(cancellationToken);

        return items.Select(ToDto).ToList();
    }

    public async Task<Dictionary<string, ItemEntity>> GetByNamesAsync(
        IReadOnlyCollection<string> names,
        CancellationToken cancellationToken)
    {
        if (names.Count == 0)
        {
            return new Dictionary<string, ItemEntity>(StringComparer.Ordinal);
        }

        var items = await db.Items
            .AsNoTracking()
            .Where(item => names.Contains(item.Name))
            .ToListAsync(cancellationToken);

        return items.ToDictionary(item => item.Name, StringComparer.Ordinal);
    }

    public async Task UpsertAsync(ItemDto input, CancellationToken cancellationToken)
    {
        var item = await db.Items.FindAsync([input.Name], cancellationToken);

        if (item is null)
        {
            db.Items.Add(new ItemEntity
            {
                Name = input.Name,
                DefaultUnit = input.UnitString,
                DefaultAmount = input.Amount,
                Fresh = input.Fresh
            });
        }
        else
        {
            item.DefaultUnit = input.UnitString;
            item.DefaultAmount = input.Amount;
            item.Fresh = input.Fresh;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(string name, CancellationToken cancellationToken)
    {
        var item = await db.Items.FindAsync([name], cancellationToken);
        if (item is null)
        {
            return false;
        }

        db.Items.Remove(item);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static ItemDto ToDto(ItemEntity item) => new()
    {
        Name = item.Name,
        UnitString = item.DefaultUnit,
        Amount = item.DefaultAmount,
        Fresh = item.Fresh
    };
}
