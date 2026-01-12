namespace CulinaryVault.Shared.Models;

public class Recipe
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public TimeSpan PrepTime { get; set; }
    public TimeSpan CookTime { get; set; }
    public int Servings { get; set; } = 1;
    public Difficulty Difficulty { get; set; } = Difficulty.Easy;
    public string CuisineType { get; set; } = string.Empty;
    public bool IsFavorite { get; set; }
    public List<Ingredient> Ingredients { get; set; } = [];
    public List<Instruction> Instructions { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
