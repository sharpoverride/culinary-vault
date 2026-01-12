using Microsoft.Playwright;

namespace CulinaryVault.E2E;

/// <summary>
/// End-to-end tests for the home page (/)
/// </summary>
[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class HomePageTests : PageTest
{
    private const string BaseUrl = "http://localhost:5101";

    [Test]
    public async Task HomePage_ShouldLoadSuccessfully()
    {
        // Navigate to home page
        await Page.GotoAsync(BaseUrl);

        // Verify page loads by checking for main elements
        await Expect(Page).ToHaveTitleAsync(new Regex(".*Cămara Culinară.*|.*Culinary.*", RegexOptions.IgnoreCase));
    }

    [Test]
    public async Task HomePage_ShouldDisplayLogo()
    {
        await Page.GotoAsync(BaseUrl);

        // Look for the logo text "Cămara Culinară" in the sidebar
        var logo = Page.GetByText("Cămara Culinară");
        await Expect(logo).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_ShouldDisplayNavigationLinks()
    {
        await Page.GotoAsync(BaseUrl);

        // Verify main navigation links are present
        var homeLink = Page.GetByRole(AriaRole.Link, new() { Name = "Acasă" });
        var newRecipeLink = Page.GetByRole(AriaRole.Link, new() { Name = "Rețetă Nouă" });
        var favoritesLink = Page.GetByRole(AriaRole.Link, new() { Name = "Favorite" });

        await Expect(homeLink).ToBeVisibleAsync();
        await Expect(newRecipeLink).ToBeVisibleAsync();
        await Expect(favoritesLink).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_ShouldDisplaySearchInput()
    {
        await Page.GotoAsync(BaseUrl);

        // Verify search input is present
        var searchInput = Page.GetByPlaceholder(new Regex(".*Caută.*|.*rețete.*", RegexOptions.IgnoreCase));
        await Expect(searchInput).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_ShouldDisplayCategoriesSection()
    {
        await Page.GotoAsync(BaseUrl);

        // Verify the "Categorii" section header is visible
        var categoriesHeader = Page.GetByText("Categorii");
        await Expect(categoriesHeader).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_ShouldDisplayTipBox()
    {
        await Page.GotoAsync(BaseUrl);

        // Verify the "Sfatul Bucătarului" tip box is visible
        var tipBoxHeader = Page.GetByText("Sfatul Bucătarului");
        await Expect(tipBoxHeader).ToBeVisibleAsync();
    }

    [Test]
    public async Task HomePage_ShouldDisplayRecipeCards_WhenRecipesExist()
    {
        await Page.GotoAsync(BaseUrl);

        // Wait for any loading to complete
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        // Check if recipe cards are displayed (seed data should have recipes)
        // Look for recipe card elements or the "Vezi Rețeta" text that appears on hover
        var recipeLinks = Page.Locator("a[href^='/recipes/']").First;

        // If recipes exist (from seed data), we should find at least one link
        var count = await Page.Locator("a[href^='/recipes/']").CountAsync();

        // Either we have recipes or we see the empty state message
        if (count > 0)
        {
            await Expect(recipeLinks).ToBeVisibleAsync();
        }
        else
        {
            // Empty state message
            var emptyState = Page.GetByText("Începe să creezi rețete delicioase");
            await Expect(emptyState).ToBeVisibleAsync();
        }
    }
}
