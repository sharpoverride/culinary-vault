using CulinaryVault.Server.Data;
using CulinaryVault.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CulinaryVault.Server.Services;

public class RecipeService : IRecipeService
{
    private readonly CulinaryVaultDbContext _context;

    public RecipeService(CulinaryVaultDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Recipe>> GetRecipesAsync()
    {
        return await _context.Recipes
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<Recipe?> GetRecipeByIdAsync(Guid id)
    {
        return await _context.Recipes.FindAsync(id);
    }

    public async Task<Recipe> CreateRecipeAsync(Recipe recipe)
    {
        recipe.Id = Guid.NewGuid();
        recipe.CreatedAt = DateTime.UtcNow;
        recipe.UpdatedAt = DateTime.UtcNow;

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        return recipe;
    }

    public async Task<Recipe?> UpdateRecipeAsync(Guid id, Recipe recipe)
    {
        var existingRecipe = await _context.Recipes.FindAsync(id);
        if (existingRecipe == null)
        {
            return null;
        }

        existingRecipe.Title = recipe.Title;
        existingRecipe.Description = recipe.Description;
        existingRecipe.ImageUrl = recipe.ImageUrl;
        existingRecipe.PrepTime = recipe.PrepTime;
        existingRecipe.CookTime = recipe.CookTime;
        existingRecipe.Servings = recipe.Servings;
        existingRecipe.Difficulty = recipe.Difficulty;
        existingRecipe.CuisineType = recipe.CuisineType;
        existingRecipe.IsFavorite = recipe.IsFavorite;
        existingRecipe.Ingredients = recipe.Ingredients;
        existingRecipe.Instructions = recipe.Instructions;
        existingRecipe.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return existingRecipe;
    }

    public async Task<bool> DeleteRecipeAsync(Guid id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return false;
        }

        _context.Recipes.Remove(recipe);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Recipe>> SearchRecipesAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetRecipesAsync();
        }

        var normalizedTerm = searchTerm.Trim().ToLowerInvariant();

        // Load all recipes and filter in memory since Ingredients is stored as JSON
        // For better performance with large datasets, consider using raw SQL or full-text search
        var recipes = await _context.Recipes.ToListAsync();

        return recipes
            .Where(r =>
                r.Title.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase) ||
                r.Description.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase) ||
                r.CuisineType.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase) ||
                r.Ingredients.Any(i => i.Name.Contains(normalizedTerm, StringComparison.OrdinalIgnoreCase)))
            .OrderByDescending(r => r.CreatedAt);
    }

    public async Task<Recipe?> ToggleFavoriteAsync(Guid id)
    {
        var recipe = await _context.Recipes.FindAsync(id);
        if (recipe == null)
        {
            return null;
        }

        recipe.IsFavorite = !recipe.IsFavorite;
        recipe.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return recipe;
    }

    public async Task<IEnumerable<Recipe>> GetFavoritesAsync()
    {
        return await _context.Recipes
            .Where(r => r.IsFavorite)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<string>> GetCuisineTypesAsync()
    {
        return await _context.Recipes
            .Where(r => !string.IsNullOrEmpty(r.CuisineType))
            .Select(r => r.CuisineType)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync();
    }

    public async Task<IEnumerable<Recipe>> GetRecipesByCuisineAsync(string cuisineType)
    {
        return await _context.Recipes
            .Where(r => r.CuisineType == cuisineType)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }
}
