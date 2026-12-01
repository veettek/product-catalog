using FluentValidation;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.Validation;

/// <summary>
/// Validation rules for <see cref="CreateProductRequest"/>.
/// </summary>
/// <remarks>
/// The same rules are mirrored in the Angular form, so the user gets immediate feedback,
/// but the API never trusts the client and always validates on its own.
/// Uniqueness of the code is not checked here – it requires access to storage and is
/// enforced atomically by the repository instead.
/// </remarks>
public sealed class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    /// <summary>Allowed characters for the product code.</summary>
    public const string CodePattern = "^[A-Za-z0-9-]+$";

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateProductRequestValidator"/> class.
    /// </summary>
    public CreateProductRequestValidator()
    {
        RuleFor(request => request.Code)
            .NotEmpty()
            .MaximumLength(Product.CodeMaxLength)
            .Matches(CodePattern)
            .WithMessage("Code can contain only letters, digits and hyphens.");

        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(Product.NameMaxLength);

        RuleFor(request => request.Price)
            .GreaterThan(0)
            // Up to 10 digits in total, 2 of them after the decimal point (e.g. 99999999.99).
            .PrecisionScale(10, 2, ignoreTrailingZeros: true);
    }
}
