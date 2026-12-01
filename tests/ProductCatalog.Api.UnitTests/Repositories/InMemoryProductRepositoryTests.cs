using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Repositories;

namespace ProductCatalog.Api.UnitTests.Repositories;

/// <summary>
/// Tests for <see cref="InMemoryProductRepository"/>, including its behaviour under concurrency.
/// </summary>
public sealed class InMemoryProductRepositoryTests
{
    private readonly InMemoryProductRepository _repository = new();

    [Fact]
    public async Task GetAllAsync_WhenEmpty_ReturnsEmptyList()
    {
        var products = await _repository.GetAllAsync();

        Assert.Empty(products);
    }

    [Fact]
    public async Task TryAddAsync_WithNewProduct_AddsItAndReturnsTrue()
    {
        // Arrange
        var product = Product.Create("TV-1", "TV", 100m);

        // Act
        var added = await _repository.TryAddAsync(product);

        // Assert
        Assert.True(added);
        Assert.Same(product, await _repository.GetByIdAsync(product.Id));
    }

    [Fact]
    public async Task TryAddAsync_WithDuplicateCodeInDifferentCase_ReturnsFalse()
    {
        // Arrange
        await _repository.TryAddAsync(Product.Create("TV-1", "TV", 100m));

        // Act
        var added = await _repository.TryAddAsync(Product.Create("tv-1", "Another TV", 200m));

        // Assert
        Assert.False(added);
        Assert.Single(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task GetByIdAsync_WhenProductDoesNotExist_ReturnsNull()
    {
        var product = await _repository.GetByIdAsync(Guid.NewGuid());

        Assert.Null(product);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsProductsOrderedByName()
    {
        // Arrange
        await _repository.TryAddAsync(Product.Create("C", "Camera", 1m));
        await _repository.TryAddAsync(Product.Create("A", "Air fryer", 1m));
        await _repository.TryAddAsync(Product.Create("B", "Blender", 1m));

        // Act
        var names = (await _repository.GetAllAsync()).Select(p => p.Name);

        // Assert
        Assert.Equal(new[] { "Air fryer", "Blender", "Camera" }, names);
    }

    [Fact]
    public async Task TryAddAsync_WhenCalledConcurrentlyWithSameCode_AddsOnlyOneProduct()
    {
        // Arrange: many parallel requests try to add a product with the same code.
        const int attempts = 100;
        var tasks = Enumerable.Range(0, attempts)
            .Select(i => Task.Run(() => _repository.TryAddAsync(Product.Create("SAME-CODE", $"Product {i}", 1m))));

        // Act
        var results = await Task.WhenAll(tasks);

        // Assert: exactly one insert wins the race.
        Assert.Single(results, added => added);
        Assert.Single(await _repository.GetAllAsync());
    }
}
