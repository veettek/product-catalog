using ProductCatalog.Api.Domain;

namespace ProductCatalog.Api.UnitTests.Domain;

/// <summary>
/// Tests for the invariants enforced by the <see cref="Product"/> entity.
/// </summary>
public sealed class ProductTests
{
    [Fact]
    public void Create_WithValidData_NormalizesCodeAndName()
    {
        // Act
        var product = Product.Create("  tv-55  ", "  OLED TV  ", 4999.99m);

        // Assert
        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("TV-55", product.Code);
        Assert.Equal("OLED TV", product.Name);
        Assert.Equal(4999.99m, product.Price);
    }

    [Fact]
    public void Create_CalledTwice_GeneratesDifferentIds()
    {
        var first = Product.Create("A-1", "First", 1m);
        var second = Product.Create("A-2", "Second", 1m);

        Assert.NotEqual(first.Id, second.Id);
    }

    [Theory]
    [InlineData("", "Name")]
    [InlineData("   ", "Name")]
    [InlineData("CODE", "")]
    [InlineData("CODE", "   ")]
    public void Create_WithMissingCodeOrName_ThrowsArgumentException(string code, string name)
    {
        Assert.ThrowsAny<ArgumentException>(() => Product.Create(code, name, 10m));
    }

    public static TheoryData<decimal> NonPositivePrices => new() { 0m, -0.01m, -100m };

    [Theory]
    [MemberData(nameof(NonPositivePrices))]
    public void Create_WithNonPositivePrice_ThrowsArgumentOutOfRangeException(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Product.Create("CODE", "Name", price));
    }

    [Fact]
    public void Create_WithTooLongCode_ThrowsArgumentException()
    {
        var tooLongCode = new string('A', Product.CodeMaxLength + 1);

        Assert.Throws<ArgumentException>(() => Product.Create(tooLongCode, "Name", 10m));
    }

    [Fact]
    public void Create_WithTooLongName_ThrowsArgumentException()
    {
        var tooLongName = new string('A', Product.NameMaxLength + 1);

        Assert.Throws<ArgumentException>(() => Product.Create("CODE", tooLongName, 10m));
    }
}
