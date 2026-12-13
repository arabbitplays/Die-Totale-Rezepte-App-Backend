using DtraBackend.Contracts;
using DtraBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DtraBackend.Controllers;

[ApiController]
[Route("item")]
public sealed class ItemController(
    ItemService itemService,
    ShoppingList shoppingList,
    ILogger<ItemController> logger) : ControllerBase
{
    [HttpGet("getAllItems")]
    public async Task<ActionResult<List<ItemDto>>> GetAllItems(CancellationToken cancellationToken)
    {
        return Ok(await itemService.GetAllAsync(cancellationToken));
    }

    [HttpPut("addItems")]
    public async Task<IActionResult> AddItems(
        [FromBody] List<ShoppingListEntryInput> items,
        CancellationToken cancellationToken)
    {
        var error = await ValidateItemsExistAsync(items, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        shoppingList.Add(items.Select(item =>
            new ShoppingListEntry(item.Name, item.Amount)));

        return Ok();
    }

    [HttpPut("removeItems")]
    public async Task<IActionResult> RemoveItems(
        [FromBody] List<ShoppingListEntryInput> items,
        CancellationToken cancellationToken)
    {
        var error = await ValidateItemsExistAsync(items, cancellationToken);
        if (error is not null)
        {
            return error;
        }

        shoppingList.Remove(items.Select(item =>
            new ShoppingListEntry(item.Name, item.Amount)));

        return Ok();
    }

    [HttpGet("list")]
    public async Task<ActionResult<List<ItemDto>>> GetShoppingList(CancellationToken cancellationToken)
    {
        var entries = shoppingList.GetEntries();
        var items = await itemService.GetByNamesAsync(
            entries.Select(entry => entry.Name).Distinct().ToList(),
            cancellationToken);

        var result = new List<ItemDto>(entries.Count);
        foreach (var entry in entries)
        {
            if (!items.TryGetValue(entry.Name, out var item))
            {
                logger.LogWarning("Shopping-list item {Item} no longer exists", entry.Name);
                continue;
            }

            result.Add(new ItemDto
            {
                Name = item.Name,
                UnitString = item.DefaultUnit,
                Amount = entry.Amount,
                Fresh = item.Fresh
            });
        }

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> AddItem(
        [FromBody] ItemDto item,
        CancellationToken cancellationToken)
    {
        try
        {
            await itemService.UpsertAsync(item, cancellationToken);
            return Content(string.Empty, "text/plain");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not save item {Item}", item.Name);
            return ServerError(exception.Message);
        }
    }

    [HttpDelete("{itemName}")]
    public async Task<IActionResult> DeleteItemByName(
        string itemName,
        CancellationToken cancellationToken)
    {
        try
        {
            if (await itemService.DeleteAsync(itemName, cancellationToken))
            {
                return Content(string.Empty, "text/plain");
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not delete item {Item}", itemName);
            return ServerError(exception.Message);
        }

        return TextStatus(StatusCodes.Status401Unauthorized, "Item name not found!");
    }

    private async Task<IActionResult?> ValidateItemsExistAsync(
        IReadOnlyCollection<ShoppingListEntryInput> items,
        CancellationToken cancellationToken)
    {
        var names = items
            .Select(item => item.Name)
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var existing = await itemService.GetByNamesAsync(names, cancellationToken);
        var missing = names.FirstOrDefault(name => !existing.ContainsKey(name));

        return missing is null
            ? null
            : ServerError($"Item {missing} is not existing");
    }

    private ContentResult ServerError(string message) =>
        TextStatus(StatusCodes.Status500InternalServerError, message);

    private ContentResult TextStatus(int statusCode, string message) => new()
    {
        StatusCode = statusCode,
        Content = message,
        ContentType = "text/plain"
    };
}
