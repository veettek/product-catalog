using Microsoft.Extensions.Logging.Abstractions;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Repositories;
using ProductCatalog.Api.Services;

namespace ProductCatalog.Api.UnitTests.Services;

/// <summary>
/// Tests for <see cref="ProductService"/>.
/// </summary>
/// <remarks>
/// The real in-memory repository is used instead of a mock: it is fast, deterministic
/// and makes the tests verify behaviour rather than interactions.
/// </remarks>
public sealed class ProductServiceTests
{
    private readonly InMemoryProductRepository _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_repository, NullLogger<ProductService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_StoresAndReturnsProduct()
    {
        // Arrange
        var request = new CreateProductRequest { Code = "tv-1", Name = " TV ", Price = 999.99m };

        // Act
        var created = await _service.CreateAsync(request);

        // Assert
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("TV-1", created.Code);
        Assert.Equal("TV", created.Name);
        Assert.Equal(999.99m, created.Price);
        Assert.NotNull(await _repository.GetByIdAsync(created.Id));
    }

    [Fact]
    public async Task CreateAsync_WithDuplicateCode_ThrowsDuplicateProductCodeException()
    {
        // Arrange
        await _service.CreateAsync(new CreateProductRequest { Code = "TV-1", Name = "TV", Price = 1m });

        // Act
        var act = () => _service.CreateAsync(new CreateProductRequest { Code = "tv-1", Name = "Other", Price = 2m });

        // Assert
        var exception = await Assert.ThrowsAsync<DuplicateProductCodeException>(act);
        Assert.Equal("TV-1", exception.Code);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedProducts()
    {
        // Arrange
        var created = await _service.CreateAsync(new CreateProductRequest { Code = "TV-1", Name = "TV", Price = 1m });

        // Act
        var products = await _service.GetAllAsync();

        // Assert
        var product = Assert.Single(products);
        Assert.Equal(created, product);
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        var product = await _service.GetByIdAsync(Guid.NewGuid());

        Assert.Null(product);
    }
}
