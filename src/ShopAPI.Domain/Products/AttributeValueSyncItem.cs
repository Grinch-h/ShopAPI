using ShopAPI.Domain.Attributes.ValueObjects;

namespace ShopAPI.Domain.Products;

public record AttributeValueSyncItem(
    int AttributeId,
    AttributeValueType ValueType,
    object? Value);