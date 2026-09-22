namespace ShopAPI.Application.Categories.Queries.GetCategoryAttributeIds;

public record CategoryTreeAttributeDto(
    int Id,
    string Name,
    string ValueType,
    string? Unit,
    bool IsActive);