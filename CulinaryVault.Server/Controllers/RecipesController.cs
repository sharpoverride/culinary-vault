using CulinaryVault.Server.Services;
using CulinaryVault.Shared.Models;
using Microsoft.AspNetCore.Mvc;

namespace CulinaryVault.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly IRecipeService _recipeService;

    public RecipesController(IRecipeService recipeService)
    {
        _recipeService = recipeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipes()
    {
        var recipes = await _recipeService.GetRecipesAsync();
        return Ok(recipes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Recipe>> GetRecipe(Guid id)
    {
        var recipe = await _recipeService.GetRecipeByIdAsync(id);
        if (recipe == null)
        {
            return NotFound();
        }
        return Ok(recipe);
    }

    [HttpPost]
    public async Task<ActionResult<Recipe>> CreateRecipe([FromBody] Recipe recipe)
    {
        var createdRecipe = await _recipeService.CreateRecipeAsync(recipe);
        return CreatedAtAction(nameof(GetRecipe), new { id = createdRecipe.Id }, createdRecipe);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Recipe>> UpdateRecipe(Guid id, [FromBody] Recipe recipe)
    {
        var updatedRecipe = await _recipeService.UpdateRecipeAsync(id, recipe);
        if (updatedRecipe == null)
        {
            return NotFound();
        }
        return Ok(updatedRecipe);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteRecipe(Guid id)
    {
        var deleted = await _recipeService.DeleteRecipeAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Recipe>>> SearchRecipes([FromQuery] string term)
    {
        if (string.IsNullOrWhiteSpace(term))
        {
            var allRecipes = await _recipeService.GetRecipesAsync();
            return Ok(allRecipes);
        }
        var recipes = await _recipeService.SearchRecipesAsync(term);
        return Ok(recipes);
    }

    [HttpPost("{id:guid}/favorite")]
    public async Task<ActionResult<Recipe>> ToggleFavorite(Guid id)
    {
        var recipe = await _recipeService.ToggleFavoriteAsync(id);
        if (recipe == null)
        {
            return NotFound();
        }
        return Ok(recipe);
    }

    [HttpGet("favorites")]
    public async Task<ActionResult<IEnumerable<Recipe>>> GetFavorites()
    {
        var favorites = await _recipeService.GetFavoritesAsync();
        return Ok(favorites);
    }

    [HttpGet("cuisine-types")]
    public async Task<ActionResult<IEnumerable<string>>> GetCuisineTypes()
    {
        var cuisineTypes = await _recipeService.GetCuisineTypesAsync();
        return Ok(cuisineTypes);
    }

    [HttpGet("cuisine/{type}")]
    public async Task<ActionResult<IEnumerable<Recipe>>> GetRecipesByCuisine(string type)
    {
        var recipes = await _recipeService.GetRecipesByCuisineAsync(type);
        return Ok(recipes);
    }
}
