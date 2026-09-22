namespace ShopAPI.Application.Attributes.Queries.GetAttributeById;

public record AttributeDetailDto(
    int Id,
    string Name,
    string ValueType,
    string? Unit,
    bool IsActive);