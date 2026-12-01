using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Repositories;

/// <summary>
/// Thread-safe, in-memory implementation of <see cref="IProductRepository"/>.
/// </summary>
/// <remarks>
/// Registered as a singleton, so a single instance is shared by all concurrent requests.
/// All access to the internal collections is therefore guarded by a lock. A simple lock
/// is preferred over concurrent collections because adding a product must update two
/// collections (products and codes) atomically.
/// Data is lost when the application restarts, which is acceptable for this exercise.
/// </remarks>
public sealed class InMemoryProductRepository : IProductRepository
{
    private readonly Lock _sync = new();
    private readonly Dictionary<Guid, Product> _products = [];
    private readonly HashSet<string> _codes = new(StringComparer.OrdinalIgnoreCase);

    /// <inheritdoc />
    public Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            // Return a snapshot so callers never enumerate the live collection.
            IReadOnlyList<Product> snapshot = _products.Values
                .OrderBy(product => product.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();

            return Task.FromResult(snapshot);
        }
    }

    /// <inheritdoc />
    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        lock (_sync)
        {
            return Task.FromResult(_products.GetValueOrDefault(id));
        }
    }

    /// <inheritdoc />
    public Task<bool> TryAddAsync(Product product, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        lock (_sync)
        {
            if (!_codes.Add(product.Code))
            {
                return Task.FromResult(false);
            }

            _products.Add(product.Id, product);
            return Task.FromResult(true);
        }
    }
}
