using ProductCatalog.Api.Data;
using ProductCatalog.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Services
// ---------------------------------------------------------------------------
builder.Services
    .AddControllers(options =>
    {
        // FluentValidation is the single source of validation rules, so the implicit
        // [Required] added by ASP.NET Core for non-nullable properties is turned off.
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    });

builder.Services
    .AddProductCatalog()
    .AddApiErrorHandling()
    .AddSwaggerDocumentation()
    .AddClientCors(builder.Configuration);

builder.Services.AddHealthChecks();

var app = builder.Build();

// ---------------------------------------------------------------------------
// HTTP pipeline (order matters)
// ---------------------------------------------------------------------------
app.UseExceptionHandler();
app.UseStatusCodePages(); // Empty error responses (e.g. 404) get a ProblemDetails body.

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options => options.DocumentTitle = "Product Catalog API");
}

if (!app.Environment.IsDevelopment())
{
    // In development the Angular dev-server proxy talks to the API over plain HTTP.
    app.UseHttpsRedirection();
}

app.UseCors(ServiceCollectionExtensions.ClientCorsPolicy);

app.MapControllers();
app.MapHealthChecks("/health");

await app.SeedProductCatalogAsync();

await app.RunAsync();

/// <summary>
/// Entry point class. Declared as public partial so that integration tests
/// can reference it from <c>WebApplicationFactory&lt;Program&gt;</c>.
/// </summary>
public partial class Program;
