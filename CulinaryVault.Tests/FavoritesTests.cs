using CulinaryVault.Server.Data;
using CulinaryVault.Server.Services;
using CulinaryVault.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace CulinaryVault.Tests;

/// <summary>
/// Unit tests for favorites functionality using in-memory database.
/// Tests the RecipeService favorite toggle and retrieval logic.
/// </summary>
public class FavoritesTests : IDisposable
{
    private readonly CulinaryVaultDbContext _context;
    private readonly RecipeService _service;

    public FavoritesTests()
    {
        var options = new DbContextOptionsBuilder<CulinaryVaultDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new CulinaryVaultDbContext(options);
        _service = new RecipeService(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private Recipe CreateTestRecipe(string title, bool isFavorite = false)
    {
        return new Recipe
        {
            Id = Guid.NewGuid(),
            Title = title,
            Description = $"Test description for {title}",
            CuisineType = "Test",
            Servings = 4,
            Difficulty = Difficulty.Easy,
            IsFavorite = isFavorite,
            Ingredients = [new Ingredient { Name = "Test Ingredient", Amount = 100, Unit = "g" }],
            Instructions = [new Instruction { StepNumber = 1, Text = "Test step" }],
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }

    [Fact]
    public async Task ToggleFavorite_NotFavorited_BecomesFavorite()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: false);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ToggleFavoriteAsync(recipe.Id);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsFavorite);
    }

    [Fact]
    public async Task ToggleFavorite_AlreadyFavorited_BecomesNotFavorite()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: true);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.ToggleFavoriteAsync(recipe.Id);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsFavorite);
    }

    [Fact]
    public async Task ToggleFavorite_NonExistentRecipe_ReturnsNull()
    {
        // Arrange
        var nonExistentId = Guid.NewGuid();

        // Act
        var result = await _service.ToggleFavoriteAsync(nonExistentId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task ToggleFavorite_TwiceOnSameRecipe_ReturnsToPreviousState()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: false);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Act
        await _service.ToggleFavoriteAsync(recipe.Id);
        var result = await _service.ToggleFavoriteAsync(recipe.Id);

        // Assert
        Assert.NotNull(result);
        Assert.False(result.IsFavorite);
    }

    [Fact]
    public async Task ToggleFavorite_UpdatesUpdatedAtTimestamp()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: false);
        var originalUpdatedAt = recipe.UpdatedAt;
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Small delay to ensure timestamp difference
        await Task.Delay(10);

        // Act
        var result = await _service.ToggleFavoriteAsync(recipe.Id);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.UpdatedAt > originalUpdatedAt);
    }

    [Fact]
    public async Task ToggleFavorite_PersistedInDatabase()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: false);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Act
        await _service.ToggleFavoriteAsync(recipe.Id);

        // Assert - Check directly from database
        var dbRecipe = await _context.Recipes.FindAsync(recipe.Id);
        Assert.NotNull(dbRecipe);
        Assert.True(dbRecipe.IsFavorite);
    }

    [Fact]
    public async Task GetFavorites_NoFavorites_ReturnsEmptyList()
    {
        // Arrange - Add recipes that are not favorited
        _context.Recipes.Add(CreateTestRecipe("Recipe 1", isFavorite: false));
        _context.Recipes.Add(CreateTestRecipe("Recipe 2", isFavorite: false));
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetFavoritesAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetFavorites_OneFavorite_ReturnsOneRecipe()
    {
        // Arrange
        _context.Recipes.Add(CreateTestRecipe("Recipe 1", isFavorite: true));
        _context.Recipes.Add(CreateTestRecipe("Recipe 2", isFavorite: false));
        _context.Recipes.Add(CreateTestRecipe("Recipe 3", isFavorite: false));
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetFavoritesAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Recipe 1", result.First().Title);
    }

    [Fact]
    public async Task GetFavorites_MultipleFavorites_ReturnsAllFavorites()
    {
        // Arrange
        _context.Recipes.Add(CreateTestRecipe("Favorite 1", isFavorite: true));
        _context.Recipes.Add(CreateTestRecipe("Not Favorite", isFavorite: false));
        _context.Recipes.Add(CreateTestRecipe("Favorite 2", isFavorite: true));
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.GetFavoritesAsync();

        // Assert
        Assert.Equal(2, result.Count());
        Assert.All(result, r => Assert.True(r.IsFavorite));
    }

    [Fact]
    public async Task GetFavorites_OrderedByCreatedAtDescending()
    {
        // Arrange
        var older = CreateTestRecipe("Older Favorite", isFavorite: true);
        older.CreatedAt = DateTime.UtcNow.AddDays(-2);

        var newer = CreateTestRecipe("Newer Favorite", isFavorite: true);
        newer.CreatedAt = DateTime.UtcNow.AddDays(-1);

        var newest = CreateTestRecipe("Newest Favorite", isFavorite: true);
        newest.CreatedAt = DateTime.UtcNow;

        _context.Recipes.AddRange(older, newer, newest);
        await _context.SaveChangesAsync();

        // Act
        var result = (await _service.GetFavoritesAsync()).ToList();

        // Assert
        Assert.Equal(3, result.Count);
        Assert.Equal("Newest Favorite", result[0].Title);
        Assert.Equal("Newer Favorite", result[1].Title);
        Assert.Equal("Older Favorite", result[2].Title);
    }

    [Fact]
    public async Task GetFavorites_AfterToggle_ReflectsChange()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: false);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Initially no favorites
        var initialFavorites = await _service.GetFavoritesAsync();
        Assert.Empty(initialFavorites);

        // Act - Toggle to favorite
        await _service.ToggleFavoriteAsync(recipe.Id);
        var afterToggle = await _service.GetFavoritesAsync();

        // Assert
        Assert.Single(afterToggle);
        Assert.Equal("Test Recipe", afterToggle.First().Title);
    }

    [Fact]
    public async Task GetFavorites_AfterUnfavorite_RemovesFromList()
    {
        // Arrange
        var recipe = CreateTestRecipe("Test Recipe", isFavorite: true);
        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync();

        // Initially one favorite
        var initialFavorites = await _service.GetFavoritesAsync();
        Assert.Single(initialFavorites);

        // Act - Toggle to unfavorite
        await _service.ToggleFavoriteAsync(recipe.Id);
        var afterToggle = await _service.GetFavoritesAsync();

        // Assert
        Assert.Empty(afterToggle);
    }

    [Fact]
    public async Task ToggleFavorite_DoesNotAffectOtherRecipes()
    {
        // Arrange
        var recipe1 = CreateTestRecipe("Recipe 1", isFavorite: false);
        var recipe2 = CreateTestRecipe("Recipe 2", isFavorite: true);
        _context.Recipes.AddRange(recipe1, recipe2);
        await _context.SaveChangesAsync();

        // Act - Toggle only recipe1
        await _service.ToggleFavoriteAsync(recipe1.Id);

        // Assert - Recipe2 should be unchanged
        var dbRecipe2 = await _context.Recipes.FindAsync(recipe2.Id);
        Assert.NotNull(dbRecipe2);
        Assert.True(dbRecipe2.IsFavorite);
    }
}
