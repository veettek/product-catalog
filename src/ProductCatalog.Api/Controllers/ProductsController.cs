using System.Net.Mime;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Services;
using ProductCatalog.Api.Validation;

namespace ProductCatalog.Api.Controllers;

/// <summary>
/// REST endpoints for the product catalog.
/// </summary>
/// <param name="productService">Product use cases.</param>
/// <param name="createValidator">Validator for new product requests.</param>
[ApiController]
[Route("api/products")]
[Produces(MediaTypeNames.Application.Json)]
public sealed class ProductsController(
    IProductService productService,
    IValidator<CreateProductRequest> createValidator) : ControllerBase
{
    /// <summary>
    /// Returns all products in the catalog.
    /// </summary>
    /// <param name="cancellationToken">Cancelled when the client aborts the request.</param>
    /// <response code="200">List of products (may be empty).</response>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ProductResponse>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await productService.GetAllAsync(cancellationToken);
        return Ok(products);
    }

    /// <summary>
    /// Returns a single product by its identifier.
    /// </summary>
    /// <param name="id">Product identifier.</param>
    /// <param name="cancellationToken">Cancelled when the client aborts the request.</param>
    /// <response code="200">The product.</response>
    /// <response code="404">Product with the given identifier does not exist.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<ProductResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var product = await productService.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    /// <summary>
    /// Adds a new product to the catalog.
    /// </summary>
    /// <param name="request">Product data.</param>
    /// <param name="cancellationToken">Cancelled when the client aborts the request.</param>
    /// <response code="201">Product created; the <c>Location</c> header points to the new resource.</response>
    /// <response code="400">The request is invalid.</response>
    /// <response code="409">A product with the same code already exists.</response>
    [HttpPost]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType<ProductResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest, MediaTypeNames.Application.ProblemJson)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict, MediaTypeNames.Application.ProblemJson)]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] CreateProductRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            validationResult.AddToModelState(ModelState);
            return ValidationProblem(ModelState);
        }

        // Duplicate codes are reported by the service via an exception,
        // which GlobalExceptionHandler translates into 409 Conflict.
        var created = await productService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
