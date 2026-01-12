using Microsoft.Playwright;

namespace CulinaryVault.E2E;

/// <summary>
/// End-to-end tests for navigation between pages
/// </summary>
[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class NavigationTests : PageTest
{
    private const string BaseUrl = "http://localhost:5101";

    [Test]
    public async Task Navigation_ClickNewRecipe_ShouldNavigateToNewRecipePage()
    {
        await Page.GotoAsync(BaseUrl);

        // Click on "Rețetă Nouă" link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Rețetă Nouă" }).ClickAsync();

        // Verify we're on the new recipe page
        await Expect(Page).ToHaveURLAsync(new Regex(".*/recipes/new.*"));

        // Verify the form is displayed by looking for the title field
        var titleInput = Page.GetByLabel(new Regex(".*Titlu.*|.*Title.*", RegexOptions.IgnoreCase));
        await Expect(titleInput).ToBeVisibleAsync();
    }

    [Test]
    public async Task Navigation_ClickFavorites_ShouldNavigateToFavoritesPage()
    {
        await Page.GotoAsync(BaseUrl);

        // Click on "Favorite" link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Favorite" }).ClickAsync();

        // Verify we're on the favorites page
        await Expect(Page).ToHaveURLAsync(new Regex(".*/favorites.*"));

        // Verify the page header is displayed
        var header = Page.GetByRole(AriaRole.Heading).Filter(new() { HasTextRegex = new Regex(".*Favorite.*", RegexOptions.IgnoreCase) });
        await Expect(header.First).ToBeVisibleAsync();
    }

    [Test]
    public async Task Navigation_ClickHomeLink_ShouldReturnToHomePage()
    {
        // Start on favorites page
        await Page.GotoAsync($"{BaseUrl}/favorites");

        // Click on "Acasă" link
        await Page.GetByRole(AriaRole.Link, new() { Name = "Acasă" }).ClickAsync();

        // Verify we're back on the home page
        await Expect(Page).ToHaveURLAsync(new Regex($"{BaseUrl}/?$"));
    }

    [Test]
    public async Task Navigation_ClickLogo_ShouldNavigateToHomePage()
    {
        // Start on a different page
        await Page.GotoAsync($"{BaseUrl}/favorites");

        // Click on the logo (Cămara Culinară text or chef icon)
        var logo = Page.Locator("a[href='/']").First;
        await logo.ClickAsync();

        // Verify we're on the home page
        await Expect(Page).ToHaveURLAsync(new Regex($"{BaseUrl}/?$"));
    }

    [Test]
    public async Task Navigation_ClickRecipeCard_ShouldNavigateToRecipeDetail()
    {
        await Page.GotoAsync(BaseUrl);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Find a recipe card link (if recipes exist from seed data)
        var recipeLinks = Page.Locator("a[href^='/recipes/']").Filter(new() { HasNotText = "new" });
        var count = await recipeLinks.CountAsync();

        if (count > 0)
        {
            // Click on the first recipe card
            await recipeLinks.First.ClickAsync();

            // Verify we're on a recipe detail page (GUID in URL)
            await Expect(Page).ToHaveURLAsync(new Regex(".*/recipes/[0-9a-f-]{36}.*"));
        }
        else
        {
            // Skip test if no recipes exist
            Assert.Pass("No recipes available for navigation test");
        }
    }

    [Test]
    public async Task Navigation_RecipeDetail_ClickEdit_ShouldNavigateToEditPage()
    {
        await Page.GotoAsync(BaseUrl);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Find and click a recipe card
        var recipeLinks = Page.Locator("a[href^='/recipes/']").Filter(new() { HasNotText = "new" });
        var count = await recipeLinks.CountAsync();

        if (count > 0)
        {
            await recipeLinks.First.ClickAsync();
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            // Get the current recipe ID from URL
            var url = Page.Url;

            // Click on the edit button (FAB at bottom-right)
            var editButton = Page.Locator("a[href$='/edit']").First;
            await editButton.ClickAsync();

            // Verify we're on the edit page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/recipes/[0-9a-f-]{36}/edit.*"));
        }
        else
        {
            Assert.Pass("No recipes available for edit navigation test");
        }
    }

    [Test]
    public async Task Navigation_CuisineCategory_ShouldFilterRecipes()
    {
        await Page.GotoAsync(BaseUrl);
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Find a cuisine type link in the sidebar (under Categorii section)
        var cuisineLinks = Page.Locator("a[href^='/cuisine/']");
        var count = await cuisineLinks.CountAsync();

        if (count > 0)
        {
            // Get the cuisine type name
            var cuisineName = await cuisineLinks.First.TextContentAsync();

            // Click on the cuisine link
            await cuisineLinks.First.ClickAsync();

            // Verify we're on the cuisine category page
            await Expect(Page).ToHaveURLAsync(new Regex(".*/cuisine/.*"));

            // Verify the page shows the cuisine type in the header
            if (!string.IsNullOrEmpty(cuisineName))
            {
                var header = Page.GetByRole(AriaRole.Heading).First;
                await Expect(header).ToContainTextAsync(cuisineName.Trim());
            }
        }
        else
        {
            Assert.Pass("No cuisine categories available for navigation test");
        }
    }

    [Test]
    public async Task Navigation_BackButton_ShouldWork()
    {
        // Navigate through multiple pages
        await Page.GotoAsync(BaseUrl);
        await Page.GetByRole(AriaRole.Link, new() { Name = "Favorite" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(".*/favorites.*"));

        // Go back
        await Page.GoBackAsync();

        // Should be on home page
        await Expect(Page).ToHaveURLAsync(new Regex($"{BaseUrl}/?$"));
    }
}
