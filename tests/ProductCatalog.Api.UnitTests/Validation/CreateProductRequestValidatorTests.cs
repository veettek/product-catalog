using FluentValidation.TestHelper;
using ProductCatalog.Api.Contracts;
using ProductCatalog.Api.Domain;
using ProductCatalog.Api.Validation;

namespace ProductCatalog.Api.UnitTests.Validation;

/// <summary>
/// Tests for <see cref="CreateProductRequestValidator"/>.
/// </summary>
public sealed class CreateProductRequestValidatorTests
{
    private readonly CreateProductRequestValidator _validator = new();

    private static CreateProductRequest ValidRequest() => new()
    {
        Code = "TV-55-OLED",
        Name = "55\" OLED TV",
        Price = 4999.99m,
    };

    [Fact]
    public void Validate_WithValidRequest_HasNoErrors()
    {
        var result = _validator.TestValidate(ValidRequest());

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData("TV 55")]   // whitespace is not allowed
    [InlineData("TV_55")]   // underscore is not allowed
    [InlineData("ABCDEFGHIJKLMNOPQRSTU")] // 21 characters
    public void Validate_WithInvalidCode_HasErrorForCode(string code)
    {
        var result = _validator.TestValidate(ValidRequest() with { Code = code });

        result.ShouldHaveValidationErrorFor(request => request.Code);
    }

    [Fact]
    public void Validate_WithEmptyName_HasErrorForName()
    {
        var result = _validator.TestValidate(ValidRequest() with { Name = "" });

        result.ShouldHaveValidationErrorFor(request => request.Name);
    }

    [Fact]
    public void Validate_WithTooLongName_HasErrorForName()
    {
        var result = _validator.TestValidate(ValidRequest() with { Name = new string('A', Product.NameMaxLength + 1) });

        result.ShouldHaveValidationErrorFor(request => request.Name);
    }

    public static TheoryData<decimal> InvalidPrices => new() { 0m, -1m, 10.999m /* more than two decimal places */ };

    public static TheoryData<decimal> ValidPrices => new() { 0.01m, 10.5m, 99999999.99m };

    [Theory]
    [MemberData(nameof(InvalidPrices))]
    public void Validate_WithInvalidPrice_HasErrorForPrice(decimal price)
    {
        var result = _validator.TestValidate(ValidRequest() with { Price = price });

        result.ShouldHaveValidationErrorFor(request => request.Price);
    }

    [Theory]
    [MemberData(nameof(ValidPrices))]
    public void Validate_WithValidPrice_HasNoErrorForPrice(decimal price)
    {
        var result = _validator.TestValidate(ValidRequest() with { Price = price });

        result.ShouldNotHaveValidationErrorFor(request => request.Price);
    }
}
