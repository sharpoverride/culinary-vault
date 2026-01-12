using System.Text.Json;
using CulinaryVault.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CulinaryVault.Server.Data;

public class CulinaryVaultDbContext : DbContext
{
    public CulinaryVaultDbContext(DbContextOptions<CulinaryVaultDbContext> options)
        : base(options)
    {
    }

    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        modelBuilder.Entity<Recipe>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Title).IsRequired().HasMaxLength(200);
            entity.Property(r => r.Description).HasMaxLength(2000);
            entity.Property(r => r.ImageUrl).HasMaxLength(500);
            entity.Property(r => r.CuisineType).HasMaxLength(100);
            entity.Property(r => r.Difficulty).HasConversion<string>();

            // Value comparer for Ingredients list
            var ingredientsComparer = new ValueComparer<List<Ingredient>>(
                (c1, c2) => JsonSerializer.Serialize(c1, jsonOptions) == JsonSerializer.Serialize(c2, jsonOptions),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => JsonSerializer.Deserialize<List<Ingredient>>(JsonSerializer.Serialize(c, jsonOptions), jsonOptions)!
            );

            // Value comparer for Instructions list
            var instructionsComparer = new ValueComparer<List<Instruction>>(
                (c1, c2) => JsonSerializer.Serialize(c1, jsonOptions) == JsonSerializer.Serialize(c2, jsonOptions),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => JsonSerializer.Deserialize<List<Instruction>>(JsonSerializer.Serialize(c, jsonOptions), jsonOptions)!
            );

            // JSON column conversion for Ingredients
            entity.Property(r => r.Ingredients)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, jsonOptions),
                    v => JsonSerializer.Deserialize<List<Ingredient>>(v, jsonOptions) ?? new List<Ingredient>()
                )
                .HasColumnType("TEXT")
                .Metadata.SetValueComparer(ingredientsComparer);

            // JSON column conversion for Instructions
            entity.Property(r => r.Instructions)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, jsonOptions),
                    v => JsonSerializer.Deserialize<List<Instruction>>(v, jsonOptions) ?? new List<Instruction>()
                )
                .HasColumnType("TEXT")
                .Metadata.SetValueComparer(instructionsComparer);

            // Index for common queries
            entity.HasIndex(r => r.IsFavorite);
            entity.HasIndex(r => r.CuisineType);
            entity.HasIndex(r => r.CreatedAt);
        });
    }
}
