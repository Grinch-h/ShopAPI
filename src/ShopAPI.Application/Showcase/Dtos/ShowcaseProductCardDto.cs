namespace ShopAPI.Application.Showcase.Dtos;

public record ShowcaseProductCardDto(
    int Id,
    string Name,
    string? ImageUrl,
    decimal? Price,
    string? Currency,
    bool InStock);
