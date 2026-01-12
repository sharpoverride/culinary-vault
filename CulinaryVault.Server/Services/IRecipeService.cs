using CulinaryVault.Shared.Models;

namespace CulinaryVault.Server.Services;

public interface IRecipeService
{
    Task<IEnumerable<Recipe>> GetRecipesAsync();
    Task<Recipe?> GetRecipeByIdAsync(Guid id);
    Task<Recipe> CreateRecipeAsync(Recipe recipe);
    Task<Recipe?> UpdateRecipeAsync(Guid id, Recipe recipe);
    Task<bool> DeleteRecipeAsync(Guid id);
    Task<IEnumerable<Recipe>> SearchRecipesAsync(string searchTerm);
    Task<Recipe?> ToggleFavoriteAsync(Guid id);
    Task<IEnumerable<Recipe>> GetFavoritesAsync();
    Task<IEnumerable<string>> GetCuisineTypesAsync();
    Task<IEnumerable<Recipe>> GetRecipesByCuisineAsync(string cuisineType);
}
