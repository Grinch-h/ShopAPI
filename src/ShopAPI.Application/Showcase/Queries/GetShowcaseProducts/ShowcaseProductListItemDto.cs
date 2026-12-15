namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;

public record ShowcaseProductListItemDto(
    int Id,
    string Name,
    string? ImageUrl,
    decimal? Price,
    string? Currency,
    bool InStock);
