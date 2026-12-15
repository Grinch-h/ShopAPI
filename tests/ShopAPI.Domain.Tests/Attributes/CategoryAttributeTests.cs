using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Domain.Tests.Attributes;

public class CategoryAttributeTests
{
    [Fact]
    public void Create_NonDecimalWithUnit_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => CategoryAttribute.Create("Цвет", "Text", "кг", true));

        Assert.Equal("Attribute.IncompatibleUnit", ex.ErrorCode);
    }

    [Fact]
    public void Create_DecimalWithUnit_KeepsUnit()
    {
        var attribute = CategoryAttribute.Create("Вес", "Decimal", " кг ", true);

        Assert.Equal("Вес", attribute.Name.Value);
        Assert.Equal("Decimal", attribute.ValueType.Value);
        Assert.Equal("кг", attribute.Unit!.Value);
        Assert.True(attribute.IsActive);
    }

    [Fact]
    public void Create_InvalidValueType_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => CategoryAttribute.Create("Цвет", "Number", null, true));

        Assert.Equal("AttributeValueType.Invalid", ex.ErrorCode);
    }

    [Fact]
    public void Toggle_ChangesIsActive()
    {
        var attribute = CategoryAttribute.Create("Цвет", "Text", null, true);

        attribute.Toggle();
        Assert.False(attribute.IsActive);

        attribute.Toggle();
        Assert.True(attribute.IsActive);
    }
}
