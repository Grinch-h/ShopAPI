using ShopAPI.Domain.AttributeValue.ValueObjects;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Categories.ValueObjects;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;
using Xunit;

namespace ShopAPI.Domain.Tests.ValueObjects;

public class ValueObjectTests
{
    [Fact]
    public void Quantity_Zero_IsAllowed()
    {
        Assert.Equal(0, new Quantity(0).Value);
    }

    [Fact]
    public void Quantity_Negative_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new Quantity(-1));

        Assert.Equal("Quantity.Negative", ex.ErrorCode);
    }

    [Theory]
    [InlineData("  a.png  ", "a.png")]
    [InlineData("folder/a.JPG", "folder/a.JPG")]
    [InlineData("a.jpeg", "a.jpeg")]
    public void Image_ValidKey_TrimsAndAcceptsJpgPng(string input, string expected)
    {
        var image = new Image(input);

        Assert.Equal(expected, image.Value);
    }

    [Theory]
    [InlineData("a.gif", "Image.UnsupportedFormat")]
    [InlineData("a b.png", "Image.InvalidKey")]
    [InlineData("   ", "Image.EmptyKey")]
    public void Image_InvalidKey_Throws(string input, string expectedCode)
    {
        var ex = Assert.Throws<DomainException>(() => new Image(input));

        Assert.Equal(expectedCode, ex.ErrorCode);
    }

    [Fact]
    public void Image_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new Image(new string('a', 201) + ".png"));

        Assert.Equal("Image.LengthOverflow", ex.ErrorCode);
    }

    [Fact]
    public void ProductName_TrimsValue()
    {
        Assert.Equal("iPhone", new ProductName("  iPhone  ").Value);
    }

    [Fact]
    public void ProductName_Empty_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new ProductName("   "));

        Assert.Equal("ProductName.Empty", ex.ErrorCode);
    }

    [Fact]
    public void ProductName_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new ProductName(new string('a', 46)));

        Assert.Equal("ProductName.LengthOverflow", ex.ErrorCode);
    }

    [Fact]
    public void ProductDescription_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new ProductDescription(new string('a', 2001)));

        Assert.Equal("ProductDescription.TooLong", ex.ErrorCode);
    }

    [Fact]
    public void CategoryName_Empty_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new CategoryName(" "));

        Assert.Equal("CategoryName.Empty", ex.ErrorCode);
    }

    [Fact]
    public void AttributeName_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new AttributeName(new string('a', 46)));

        Assert.Equal("AttributeName.LengthOverflow", ex.ErrorCode);
    }

    [Fact]
    public void AttributeUnit_TooLong_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new AttributeUnit(new string('a', 26)));

        Assert.Equal("AttributeUnit.LengthOverflow", ex.ErrorCode);
    }

    [Theory]
    [InlineData("Text")]
    [InlineData("Decimal")]
    [InlineData("Bool")]
    public void AttributeValueType_AllowedCodes_AreAccepted(string code)
    {
        Assert.Equal(code, new AttributeValueType(code).Value);
    }

    [Fact]
    public void AttributeValueType_InvalidCode_Throws()
    {
        var ex = Assert.Throws<DomainException>(() => new AttributeValueType("Number"));

        Assert.Equal("AttributeValueType.Invalid", ex.ErrorCode);
    }

    [Fact]
    public void StringValue_TrimsAndValidates()
    {
        Assert.Equal("abc", new StringValue("  abc  ").Value);

        var empty = Assert.Throws<DomainException>(() => new StringValue(" "));
        Assert.Equal("StringValue.Empty", empty.ErrorCode);

        var tooLong = Assert.Throws<DomainException>(() => new StringValue(new string('a', 51)));
        Assert.Equal("StringValue.TooLong", tooLong.ErrorCode);
    }
}
