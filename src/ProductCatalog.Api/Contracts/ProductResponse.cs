using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Contracts;

/// <summary>
/// Product representation returned by the API.
/// </summary>
/// <remarks>
/// A dedicated response type decouples the public API contract from the domain entity,
/// so the entity can evolve without breaking API clients.
/// </remarks>
/// <param name="Id">Unique identifier.</param>
/// <param name="Code">Unique product code.</param>
/// <param name="Name">Product name.</param>
/// <param name="Price">Product price.</param>
public sealed record ProductResponse(Guid Id, string Code, string Name, decimal Price)
{
    /// <summary>Maps a domain entity to its API representation.</summary>
    /// <param name="product">The entity to map.</param>
    public static ProductResponse FromEntity(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return new ProductResponse(product.Id, product.Code, product.Name, product.Price);
    }
}
