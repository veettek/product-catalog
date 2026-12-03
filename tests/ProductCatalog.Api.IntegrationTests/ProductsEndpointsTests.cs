using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.IntegrationTests.Infrastructure;

namespace ProductCatalog.Api.IntegrationTests;

/// <summary>
/// End-to-end tests of the HTTP API: routing, model binding, validation,
/// status codes and error responses, running against the real application pipeline.
/// </summary>
/// <remarks>
/// xUnit creates a new instance of this class for each test, so each test gets its
/// own application instance and therefore its own, empty in-memory repository.
/// </remarks>
public sealed class ProductsEndpointsTests : IDisposable
{
    private const string ProductsUrl = "/api/products";

    private readonly ProductCatalogApiFactory _factory = new();
    private readonly HttpClient _client;

    public ProductsEndpointsTests()
    {
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private static CreateProductRequest ValidRequest(string code = "TV-55-OLED") => new()
    {
        Code = code,
        Name = "55\" OLED TV",
        Price = 4999.99m,
    };

    [Fact]
    public async Task GetProducts_WhenCatalogIsEmpty_ReturnsOkWithEmptyList()
    {
        // Act
        var response = await _client.GetAsync(ProductsUrl);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var products = await response.Content.ReadFromJsonAsync<List<ProductResponse>>();
        Assert.NotNull(products);
        Assert.Empty(products);
    }

    [Fact]
    public async Task CreateProduct_WithValidPayload_Returns201WithLocationAndCreatedProduct()
    {
        // Act
        var response = await _client.PostAsJsonAsync(ProductsUrl, ValidRequest());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(created);
        Assert.NotEqual(Guid.Empty, created.Id);
        Assert.Equal("TV-55-OLED", created.Code);
        Assert.Equal(4999.99m, created.Price);

        // The Location header must point to a resource that returns the same product.
        Assert.NotNull(response.Headers.Location);
        var fetched = await _client.GetFromJsonAsync<ProductResponse>(response.Headers.Location);
        Assert.Equal(created, fetched);
    }

    [Fact]
    public async Task CreateProduct_ThenGetProducts_ReturnsCreatedProduct()
    {
        // Arrange
        var createResponse = await _client.PostAsJsonAsync(ProductsUrl, ValidRequest());
        var created = await createResponse.Content.ReadFromJsonAsync<ProductResponse>();

        // Act
        var products = await _client.GetFromJsonAsync<List<ProductResponse>>(ProductsUrl);

        // Assert
        Assert.NotNull(products);
        Assert.Equal(created, Assert.Single(products));
    }

    /// <summary>Invalid payloads together with the field expected to be reported as invalid.</summary>
    public static TheoryData<string, string, decimal, string> InvalidPayloads => new()
    {
        { "", "TV", 10m, "Code" },
        { "TV 55", "TV", 10m, "Code" },
        { "TV-1", "", 10m, "Name" },
        { "TV-1", "TV", 0m, "Price" },
        { "TV-1", "TV", -5m, "Price" },
        { "TV-1", "TV", 10.999m, "Price" },
    };

    [Theory]
    [MemberData(nameof(InvalidPayloads))]
    public async Task CreateProduct_WithInvalidPayload_Returns400WithFieldError(
        string code, string name, decimal price, string expectedErrorField)
    {
        // Arrange
        var request = new CreateProductRequest { Code = code, Name = name, Price = price };

        // Act
        var response = await _client.PostAsJsonAsync(ProductsUrl, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(problem.Errors.Keys, key => key.Equals(expectedErrorField, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task CreateProduct_WithMalformedJson_Returns400()
    {
        // Arrange
        using var content = new StringContent("{ not valid json", System.Text.Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync(ProductsUrl, content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateCode_Returns409Conflict()
    {
        // Arrange
        await _client.PostAsJsonAsync(ProductsUrl, ValidRequest("TV-1"));

        // Act: same code, different letter case.
        var response = await _client.PostAsJsonAsync(ProductsUrl, ValidRequest("tv-1"));

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal(StatusCodes.Status409Conflict, problem.Status);
    }

    [Fact]
    public async Task GetProductById_WhenProductDoesNotExist_Returns404()
    {
        var response = await _client.GetAsync($"{ProductsUrl}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
