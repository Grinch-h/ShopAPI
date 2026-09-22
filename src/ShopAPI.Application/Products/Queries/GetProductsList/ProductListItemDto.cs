namespace ShopAPI.Application.Products.Queries.GetProductsList;

public record ProductListItemDto(
    int Id,
    string Name,
    string? MainImageUrl,
    decimal? PriceValue,
    string? PriceCurrency,
    int? Quantity,
    bool IsActive,
    int CategoryId);