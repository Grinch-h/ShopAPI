using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Domain.Tests.AttributeValue;

public class AttributeValueFactoryTests
{
    [Fact]
    public void Create_TextFromString_TrimsAndHasValue()
    {
        var value = AttributeValueFactory.Create(1, AttributeValueType.Text, "  abc  ");

        var text = Assert.IsType<TextAttributeValue>(value);
        Assert.True(text.HasValue);
        Assert.Equal("abc", text.GetRawValue());
    }

    [Fact]
    public void Create_TextFromNull_HasNoValue()
    {
        var value = AttributeValueFactory.Create(1, AttributeValueType.Text, null);

        Assert.False(value.HasValue);
    }

    [Fact]
    public void Create_TextFromNonString_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => AttributeValueFactory.Create(1, AttributeValueType.Text, 123));

        Assert.Equal("AttributeValue.InvalidStringType", ex.ErrorCode);
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(6L, 6)]
    [InlineData("12.5", 12.5)]
    public void Create_DecimalFromSupportedSources_Parses(object source, decimal expected)
    {
        var value = AttributeValueFactory.Create(1, AttributeValueType.Decimal, source);

        Assert.IsType<DecimalAttributeValue>(value);
        Assert.Equal(expected, value.GetRawValue());
    }

    [Fact]
    public void Create_DecimalFromInvalidString_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => AttributeValueFactory.Create(1, AttributeValueType.Decimal, "abc"));

        Assert.Equal("AttributeValue.InvalidDecimal", ex.ErrorCode);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData("false", false)]
    public void Create_BoolFromSupportedSources_Parses(object source, bool expected)
    {
        var value = AttributeValueFactory.Create(1, AttributeValueType.Bool, source);

        Assert.IsType<BoolAttributeValue>(value);
        Assert.Equal(expected, value.GetRawValue());
    }

    [Fact]
    public void Create_BoolFromNull_HasNoValue()
    {
        Assert.False(AttributeValueFactory.Create(1, AttributeValueType.Bool, null).HasValue);
    }

    [Fact]
    public void Create_BoolFromInvalidString_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => AttributeValueFactory.Create(1, AttributeValueType.Bool, "yes"));

        Assert.Equal("AttributeValue.InvalidBool", ex.ErrorCode);
    }

    [Fact]
    public void Create_InvalidAttributeId_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => AttributeValueFactory.Create(0, AttributeValueType.Text, "a"));

        Assert.Equal("AttributeValue.InvalidAttributeId", ex.ErrorCode);
    }

    [Fact]
    public void CopyValueFrom_SameType_UpdatesExistingInstance()
    {
        var existing = TextAttributeValue.Create(1, "old");
        var source = TextAttributeValue.Create(1, "new");

        existing.CopyValueFrom(source);

        Assert.Equal("new", existing.GetRawValue());
    }

    [Fact]
    public void CopyValueFrom_DifferentType_Throws()
    {
        var existing = TextAttributeValue.Create(1, "old");
        var source = DecimalAttributeValue.Create(1, 10m);

        var ex = Assert.Throws<DomainException>(() => existing.CopyValueFrom(source));

        Assert.Equal("TextAttributeValue.TypeMismatch", ex.ErrorCode);
    }
}
