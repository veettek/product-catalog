using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Repositories;

namespace ProductCatalog.Api.Services;

/// <summary>
/// Default implementation of <see cref="IProductService"/>.
/// </summary>
/// <param name="repository">Product storage.</param>
/// <param name="logger">Logger.</param>
public sealed class ProductService(IProductRepository repository, ILogger<ProductService> logger) : IProductService
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);
        return products.Select(ProductResponse.FromEntity).ToList();
    }

    /// <inheritdoc />
    public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ProductResponse.FromEntity(product);
    }

    /// <inheritdoc />
    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var product = Product.Create(request.Code, request.Name, request.Price);

        if (!await repository.TryAddAsync(product, cancellationToken))
        {
            throw new DuplicateProductCodeException(product.Code);
        }

        logger.LogInformation("Product {ProductId} with code {ProductCode} was added to the catalog", product.Id, product.Code);

        return ProductResponse.FromEntity(product);
    }
}
