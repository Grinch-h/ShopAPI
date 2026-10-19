namespace ShopAPI.Application.Products.Queries.GetProductById;

public record ProductBreadcrumbDto(int Id, string Name);

public record ProductImageDto(int Id, string ImageUrl, int Order);

public record ProductAttributeValueDto(
    int AttributeId,
    string AttributeName,
    string ValueType,
    string? Unit,
    bool IsAttributeActive,
    string? TextValue,
    decimal? DecimalValue,
    bool? BoolValue);

public record ProductDetailDto(
    int Id,
    string Name,
    string? MainImageUrl,
    decimal? PriceValue,
    string? PriceCurrency,
    int? Quantity,
    string? Description,
    bool IsActive,
    int CategoryId,
    string CategoryName,
    IReadOnlyList<ProductImageDto> AdditionalImages,
    IReadOnlyList<ProductAttributeValueDto> AttributeValues,
    IReadOnlyList<ProductBreadcrumbDto> Breadcrumbs,
    uint RowVersion);