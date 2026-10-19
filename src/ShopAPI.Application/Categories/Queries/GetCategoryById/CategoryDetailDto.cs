namespace ShopAPI.Application.Categories.Queries.GetCategoryById;

public record CategoryBreadcrumbDto(int Id, string Name);

public record CategoryAttributeInfoDto(
    int Id,
    string Name,
    string ValueType,
    string? Unit,
    bool IsActive,
    bool IsOwn);

public record CategoryDetailDto(
    int Id,
    string Name,
    string? ImageUrl,
    bool IsActive,
    int? ParentCategoryId,
    IReadOnlyList<CategoryAttributeInfoDto> Attributes,
    IReadOnlyList<CategoryBreadcrumbDto> Breadcrumbs,
    uint RowVersion);