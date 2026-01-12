using CulinaryVault.Client.Pages;
using CulinaryVault.Server.Components;
using CulinaryVault.Server.Data;
using CulinaryVault.Server.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

// Add API controllers
builder.Services.AddControllers();

// Configure SQLite database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=Data/culinary-vault.db";
builder.Services.AddDbContext<CulinaryVaultDbContext>(options =>
    options.UseSqlite(connectionString));

// Register application services
builder.Services.AddScoped<IRecipeService, RecipeService>();

// Configure HttpClient for server-side Blazor components
builder.Services.AddHttpClient();

// Add health checks
builder.Services.AddHealthChecks();
builder.Services.AddScoped(sp =>
{
    var httpClientFactory = sp.GetRequiredService<IHttpClientFactory>();
    var httpClient = httpClientFactory.CreateClient();
    var navigationManager = sp.GetService<Microsoft.AspNetCore.Components.NavigationManager>();
    if (navigationManager != null)
    {
        httpClient.BaseAddress = new Uri(navigationManager.BaseUri);
    }
    return httpClient;
});

var app = builder.Build();

// Ensure database is created and migrations are applied
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CulinaryVaultDbContext>();
    dbContext.Database.Migrate();

    // Seed sample data if database is empty
    await SeedData.InitializeAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

// Map API controllers
app.MapControllers();

// Map health check endpoint for Docker health checks
app.MapHealthChecks("/health");

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(CulinaryVault.Client._Imports).Assembly);

app.Run();
