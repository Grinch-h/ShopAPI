using MediatR;
using ShopAPI.Application.Products.Dtos;

namespace ShopAPI.Application.Products.Commands.CreateProductCommand;

public record CreateProductCommand(
    string Name,
    int CategoryId,
    MoneyInputDto? Price,
    int? Quantity,
    string? MainImageUrl,
    IReadOnlyList<string>? AdditionalImageUrls,
    string? Description,
    bool IsActive,
    IReadOnlyList<AttributeValueInputDto>? AttributeValues) : IRequest<int>;