using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Repositories;

/// <summary>
/// Abstraction over product storage.
/// </summary>
/// <remarks>
/// The rest of the application depends only on this interface, so the in-memory
/// implementation can be replaced with a database-backed one (e.g. EF Core)
/// without touching services or controllers.
/// </remarks>
public interface IProductRepository
{
    /// <summary>Returns all products ordered by name.</summary>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Returns the product with the given identifier, or <see langword="null"/> when it does not exist.</summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a product if its code is not used yet.
    /// </summary>
    /// <param name="product">Product to add.</param>
    /// <param name="cancellationToken">Token used to cancel the operation.</param>
    /// <returns>
    /// <see langword="true"/> when the product was added; <see langword="false"/> when
    /// another product with the same code (case-insensitive) already exists.
    /// </returns>
    /// <remarks>
    /// The uniqueness check and the insert are a single atomic operation, which avoids
    /// a race condition between "check if exists" and "add" under concurrent requests.
    /// </remarks>
    Task<bool> TryAddAsync(Product product, CancellationToken cancellationToken = default);
}
