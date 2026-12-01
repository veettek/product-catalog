using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace ProductCatalog.Api.IntegrationTests.Infrastructure;

/// <summary>
/// Hosts the whole API in memory for integration tests.
/// </summary>
/// <remarks>
/// Seeding is disabled so every test starts with an empty, predictable catalog.
/// </remarks>
public sealed class ProductCatalogApiFactory : WebApplicationFactory<Program>
{
    /// <inheritdoc />
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("SeedData:Enabled", "false");
    }
}
