using ProductCatalog.Api.Contracts;

namespace ProductCatalog.Api.Services;

/// <summary>
/// Application service with product catalog use cases.
/// </summary>
/// <remarks>
/// Keeps business logic out of the controller, which is then responsible only
/// for HTTP concerns (routing, status codes, model binding).
/// </remarks>
public interface IProductService
{
    /// <summary>Returns all products in the catalog.</summary>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns a single product, or <see langword="null"/> when it does not exist.</summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Adds a new product to the catalog.</summary>
    /// <param name="request">Already validated request.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>The created product.</returns>
    /// <exception cref="Domain.DuplicateProductCodeException">Thrown when the product code is already taken.</exception>
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
}
