namespace ProductCatalog.Api.Domain;

/// <summary>
/// Thrown when a product with the same code already exists in the catalog.
/// </summary>
/// <remarks>
/// Mapped to <c>409 Conflict</c> by <see cref="Infrastructure.GlobalExceptionHandler"/>.
/// </remarks>
public sealed class DuplicateProductCodeException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DuplicateProductCodeException"/> class.
    /// </summary>
    /// <param name="code">The code that is already taken.</param>
    public DuplicateProductCodeException(string code)
        : base($"A product with code '{code}' already exists.")
    {
        Code = code;
    }

    /// <summary>The code that caused the conflict.</summary>
    public string Code { get; }
}
