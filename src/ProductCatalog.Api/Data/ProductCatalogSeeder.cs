using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Repositories;

namespace ProductCatalog.Api.Data;

/// <summary>
/// Fills the catalog with sample products, so the UI is not empty on first run.
/// </summary>
/// <remarks>
/// Controlled by the <c>SeedData:Enabled</c> configuration setting.
/// Integration tests disable it to start from a predictable, empty catalog.
/// </remarks>
public static class ProductCatalogSeeder
{
    private static readonly (string Code, string Name, decimal Price)[] SampleProducts =
    [
        ("TV-55-OLED", "55\" OLED TV", 4999.99m),
        ("PHONE-128", "Smartphone 128 GB", 2499.00m),
        ("LAPTOP-15", "Laptop 15.6\" 16 GB RAM", 3799.00m),
        ("HEADPH-BT", "Wireless Bluetooth Headphones", 349.90m),
    ];

    /// <summary>
    /// Adds the sample products when seeding is enabled in configuration.
    /// </summary>
    /// <param name="app">The built web application.</param>
    public static async Task SeedProductCatalogAsync(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);

        if (!app.Configuration.GetValue<bool>("SeedData:Enabled"))
        {
            return;
        }

        var repository = app.Services.GetRequiredService<IProductRepository>();

        foreach (var (code, name, price) in SampleProducts)
        {
            await repository.TryAddAsync(Product.Create(code, name, price));
        }
    }
}
