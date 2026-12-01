using FluentValidation;
using Microsoft.OpenApi;
using ProductCatalog.Api.Infrastructure;
using ProductCatalog.Api.Repositories;
using ProductCatalog.Api.Services;

namespace ProductCatalog.Api.Extensions;

/// <summary>
/// Dependency injection registrations, grouped by concern to keep <c>Program.cs</c> short.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>Name of the CORS policy used by the Angular client.</summary>
    public const string ClientCorsPolicy = "Client";

    /// <summary>
    /// Registers the product catalog application services.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public static IServiceCollection AddProductCatalog(this IServiceCollection services)
    {
        // Singleton: the in-memory store must survive between requests.
        services.AddSingleton<IProductRepository, InMemoryProductRepository>();

        // Scoped: one instance per HTTP request (stateless, but this is the usual
        // lifetime for application services and would work with a DbContext later).
        services.AddScoped<IProductService, ProductService>();

        // Registers all validators from this assembly.
        services.AddValidatorsFromAssemblyContaining<Program>();

        return services;
    }

    /// <summary>
    /// Registers RFC 9457 ProblemDetails support and the global exception handler.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public static IServiceCollection AddApiErrorHandling(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        return services;
    }

    /// <summary>
    /// Registers Swagger (OpenAPI) document generation, including XML comments.
    /// </summary>
    /// <param name="services">The service collection.</param>
    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Product Catalog API",
                Version = "v1",
                Description = "REST API for browsing and adding products to the catalog.",
            });

            var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
            options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
        });

        return services;
    }

    /// <summary>
    /// Registers a CORS policy that allows the configured front-end origins.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="configuration">Application configuration (reads <c>Cors:AllowedOrigins</c>).</param>
    public static IServiceCollection AddClientCors(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

        services.AddCors(options => options.AddPolicy(ClientCorsPolicy, policy => policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .WithExposedHeaders("Location")));

        return services;
    }
}
