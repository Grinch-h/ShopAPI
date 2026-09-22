using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Products;

namespace ShopAPI.Application.Products.Dtos;

public static class AttributeValueInputDtoExtensions
{
    public static IReadOnlyList<AttributeValueSyncItem> ToSyncItems(
        this IReadOnlyList<AttributeValueInputDto>? dtos)
    {
        if (dtos is null || dtos.Count == 0)
            return Array.Empty<AttributeValueSyncItem>();

        var result = new List<AttributeValueSyncItem>(dtos.Count);
        foreach (var dto in dtos)
            result.Add(dto.ToSyncItem());

        return result;
    }

    private static AttributeValueSyncItem ToSyncItem(this AttributeValueInputDto dto)
    {
        var valueType = new AttributeValueType(dto.ValueType);

        object? value = dto.ValueType switch
        {
            "Text" => dto.TextValue,
            "Decimal" => dto.DecimalValue,
            "Bool" => dto.BoolValue,
            _ => null
        };

        return new AttributeValueSyncItem(dto.AttributeId, valueType, value);
    }
}