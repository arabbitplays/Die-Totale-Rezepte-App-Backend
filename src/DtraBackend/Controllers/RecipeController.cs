using DtraBackend.Contracts;
using DtraBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DtraBackend.Controllers;

[ApiController]
[Route("recipe")]
public sealed class RecipeController(
    RecipeService recipeService,
    ILogger<RecipeController> logger) : ControllerBase
{
    [HttpGet("getAllNames")]
    public async Task<ActionResult<string[]>> GetAllRecipeNames(CancellationToken cancellationToken)
    {
        var names = await recipeService.GetAllNamesAsync(cancellationToken);
        return Ok(names.ToArray());
    }

    [HttpGet("{recipeName}")]
    public async Task<IActionResult> GetRecipeByName(
        string recipeName,
        CancellationToken cancellationToken)
    {
        var recipe = await recipeService.GetByNameAsync(recipeName, cancellationToken);
        if (recipe is null)
        {
            // The old Spring endpoint returned 200 with an empty body for unknown names.
            return Content(string.Empty, "application/json");
        }

        return Ok(RecipeService.ToDto(recipe));
    }

    [HttpPost]
    [Authorize(Roles = "ADMIN")]
    public async Task<IActionResult> AddRecipe(
        [FromBody] RecipeInput recipe,
        CancellationToken cancellationToken)
    {
        try
        {
            var entity = await recipeService.BuildEntityAsync(recipe, cancellationToken);
            await recipeService.UpsertAsync(entity, cancellationToken);
            return Content(string.Empty, "text/plain");
        }
        catch (RecipeValidationException exception)
        {
            return TextStatus(StatusCodes.Status500InternalServerError, exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not save recipe {Recipe}", recipe.Name);
            return TextStatus(StatusCodes.Status500InternalServerError, exception.Message);
        }
    }

    [HttpDelete("{recipeName}")]
    public async Task<IActionResult> DeleteRecipeByName(
        string recipeName,
        CancellationToken cancellationToken)
    {
        try
        {
            if (await recipeService.DeleteAsync(recipeName, cancellationToken))
            {
                return Content(string.Empty, "text/plain");
            }
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Could not delete recipe {Recipe}", recipeName);
            return TextStatus(StatusCodes.Status500InternalServerError, exception.Message);
        }

        return TextStatus(420, "Recipe name not found!");
    }

    private ContentResult TextStatus(int statusCode, string message) => new()
    {
        StatusCode = statusCode,
        Content = message,
        ContentType = "text/plain"
    };
}
