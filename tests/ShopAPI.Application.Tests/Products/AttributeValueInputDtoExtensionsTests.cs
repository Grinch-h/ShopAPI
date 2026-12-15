using ShopAPI.Application.Products.Dtos;
using Xunit;

namespace ShopAPI.Application.Tests.Products;

public class AttributeValueInputDtoExtensionsTests
{
    [Fact]
    public void ToSyncItems_NullOrEmpty_ReturnsEmpty()
    {
        Assert.Empty(AttributeValueInputDtoExtensions.ToSyncItems(null));
        Assert.Empty(Array.Empty<AttributeValueInputDto>().ToSyncItems());
    }

    [Fact]
    public void ToSyncItems_MapsTypeAndValue()
    {
        var dtos = new[]
        {
            new AttributeValueInputDto(1, "Text", "Чёрный", null, null),
            new AttributeValueInputDto(2, "Decimal", null, 12.5m, null),
            new AttributeValueInputDto(3, "Bool", null, null, true),
        };

        var items = dtos.ToSyncItems();

        Assert.Equal(3, items.Count);
        Assert.Equal("Text", items[0].ValueType.Value);
        Assert.Equal("Чёрный", items[0].Value);
        Assert.Equal(12.5m, items[1].Value);
        Assert.Equal(true, items[2].Value);
    }

    [Fact]
    public void ToSyncItems_InvalidType_Throws()
    {
        var dtos = new[] { new AttributeValueInputDto(1, "Number", null, null, null) };

        var ex = Assert.Throws<Domain.Shared.Exceptions.DomainException>(() => dtos.ToSyncItems());

        Assert.Equal("AttributeValueType.Invalid", ex.ErrorCode);
    }
}
