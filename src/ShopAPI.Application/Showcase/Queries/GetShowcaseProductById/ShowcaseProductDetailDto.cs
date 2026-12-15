namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;

public record ShowcaseProductAttributeDto(
    string Name,
    string ValueType,
    string? Unit,
    string? Value);

public record ShowcaseProductDetailDto(
    int Id,
    string Name,
    string? Description,
    string? MainImageUrl,
    IReadOnlyList<string> AdditionalImages,
    decimal? Price,
    string? Currency,
    bool InStock,
    CategoryRefDto Category,
    IReadOnlyList<BreadcrumbItemDto> Breadcrumbs,
    IReadOnlyList<ShowcaseProductAttributeDto> Attributes);

public record CategoryRefDto(int Id, string Name);

public record BreadcrumbItemDto(int Id, string Name);
