namespace CulinaryVault.Tests;

/// <summary>
/// Unit tests for recipe scaling calculations.
/// Tests the formula: (currentServings / originalServings) * originalAmount
/// </summary>
public class RecipeScalingTests
{
    /// <summary>
    /// Calculates the scaled amount for an ingredient based on servings.
    /// This mirrors the logic in RecipeScaling.razor component.
    /// </summary>
    private static decimal CalculateScaledAmount(int currentServings, int originalServings, decimal originalAmount)
    {
        if (originalServings == 0) return originalAmount;
        return (currentServings / (decimal)originalServings) * originalAmount;
    }

    /// <summary>
    /// Formats a scaled ingredient amount for display.
    /// </summary>
    private static string FormatScaledAmount(decimal scaledAmount)
    {
        return scaledAmount.ToString("0.##");
    }

    [Fact]
    public void ScaleAmount_SameServings_ReturnsOriginalAmount()
    {
        // Arrange
        int originalServings = 4;
        int currentServings = 4;
        decimal originalAmount = 200m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(200m, result);
    }

    [Fact]
    public void ScaleAmount_DoubleServings_DoubleAmount()
    {
        // Arrange
        int originalServings = 2;
        int currentServings = 4;
        decimal originalAmount = 100m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(200m, result);
    }

    [Fact]
    public void ScaleAmount_HalfServings_HalfAmount()
    {
        // Arrange
        int originalServings = 4;
        int currentServings = 2;
        decimal originalAmount = 200m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void ScaleAmount_TripleServings_TripleAmount()
    {
        // Arrange
        int originalServings = 2;
        int currentServings = 6;
        decimal originalAmount = 50m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(150m, result);
    }

    [Fact]
    public void ScaleAmount_OneServing_ScalesCorrectly()
    {
        // Arrange
        int originalServings = 4;
        int currentServings = 1;
        decimal originalAmount = 400m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void ScaleAmount_FractionalResult_CalculatesCorrectly()
    {
        // Arrange
        int originalServings = 4;
        int currentServings = 3;
        decimal originalAmount = 100m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(75m, result);
    }

    [Fact]
    public void ScaleAmount_ZeroOriginalServings_ReturnsOriginalAmount()
    {
        // Arrange - edge case protection
        int originalServings = 0;
        int currentServings = 4;
        decimal originalAmount = 100m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(100m, result);
    }

    [Fact]
    public void ScaleAmount_ZeroAmount_ReturnsZero()
    {
        // Arrange
        int originalServings = 4;
        int currentServings = 8;
        decimal originalAmount = 0m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(0m, result);
    }

    [Fact]
    public void ScaleAmount_DecimalOriginalAmount_ScalesCorrectly()
    {
        // Arrange - e.g., 2.5 cups of flour
        int originalServings = 4;
        int currentServings = 8;
        decimal originalAmount = 2.5m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(5m, result);
    }

    [Fact]
    public void ScaleAmount_SmallFraction_CalculatesCorrectly()
    {
        // Arrange - e.g., 0.25 tsp of salt scaled down
        int originalServings = 4;
        int currentServings = 2;
        decimal originalAmount = 0.25m;

        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(0.125m, result);
    }

    [Theory]
    [InlineData(4, 4, 100, 100)]      // Same servings
    [InlineData(2, 4, 200, 100)]      // Half servings
    [InlineData(8, 4, 100, 200)]      // Double servings
    [InlineData(6, 2, 50, 150)]       // Triple servings
    [InlineData(1, 4, 400, 100)]      // Quarter servings
    [InlineData(3, 4, 100, 75)]       // Fractional servings
    public void ScaleAmount_VariousScenarios_CalculatesCorrectly(
        int currentServings, int originalServings, decimal originalAmount, decimal expectedAmount)
    {
        // Act
        var result = CalculateScaledAmount(currentServings, originalServings, originalAmount);

        // Assert
        Assert.Equal(expectedAmount, result);
    }

    [Fact]
    public void FormatScaledAmount_WholeNumber_FormatsWithoutDecimals()
    {
        // Arrange
        decimal amount = 100m;

        // Act
        var result = FormatScaledAmount(amount);

        // Assert
        Assert.Equal("100", result);
    }

    [Fact]
    public void FormatScaledAmount_OneDecimal_FormatsCorrectly()
    {
        // Arrange
        decimal amount = 2.5m;

        // Act
        var result = FormatScaledAmount(amount);

        // Assert
        Assert.Equal("2.5", result);
    }

    [Fact]
    public void FormatScaledAmount_TwoDecimals_FormatsCorrectly()
    {
        // Arrange
        decimal amount = 0.25m;

        // Act
        var result = FormatScaledAmount(amount);

        // Assert
        Assert.Equal("0.25", result);
    }

    [Fact]
    public void FormatScaledAmount_ManyDecimals_TruncatesToTwo()
    {
        // Arrange
        decimal amount = 0.333333m;

        // Act
        var result = FormatScaledAmount(amount);

        // Assert
        Assert.Equal("0.33", result);
    }

    [Theory]
    [InlineData(100, "100")]
    [InlineData(2.5, "2.5")]
    [InlineData(0.25, "0.25")]
    [InlineData(0.333333, "0.33")]
    [InlineData(1.10, "1.1")]
    [InlineData(0, "0")]
    public void FormatScaledAmount_VariousAmounts_FormatsCorrectly(decimal amount, string expected)
    {
        // Act
        var result = FormatScaledAmount(amount);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ScaleIngredients_MultipleIngredients_AllScaleCorrectly()
    {
        // Arrange - simulating scaling a full recipe
        int originalServings = 4;
        int currentServings = 8;
        var ingredients = new[]
        {
            (Name: "Flour", Amount: 250m, Unit: "g"),
            (Name: "Sugar", Amount: 100m, Unit: "g"),
            (Name: "Butter", Amount: 125m, Unit: "g"),
            (Name: "Eggs", Amount: 2m, Unit: "pieces"),
            (Name: "Salt", Amount: 0.5m, Unit: "tsp")
        };

        // Act & Assert
        Assert.Equal(500m, CalculateScaledAmount(currentServings, originalServings, ingredients[0].Amount));
        Assert.Equal(200m, CalculateScaledAmount(currentServings, originalServings, ingredients[1].Amount));
        Assert.Equal(250m, CalculateScaledAmount(currentServings, originalServings, ingredients[2].Amount));
        Assert.Equal(4m, CalculateScaledAmount(currentServings, originalServings, ingredients[3].Amount));
        Assert.Equal(1m, CalculateScaledAmount(currentServings, originalServings, ingredients[4].Amount));
    }
}
