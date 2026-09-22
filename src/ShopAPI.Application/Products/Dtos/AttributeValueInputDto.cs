namespace ShopAPI.Application.Products.Dtos;

public record AttributeValueInputDto(
    int AttributeId,
    string ValueType,
    string? TextValue,
    decimal? DecimalValue,
    bool? BoolValue);