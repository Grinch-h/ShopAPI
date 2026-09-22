namespace ShopAPI.Application.Attributes.Queries.GetAttributesList;

public record AttributeListItemDto(
    int Id,
    string Name,
    string ValueType,
    string? Unit,
    bool IsActive);