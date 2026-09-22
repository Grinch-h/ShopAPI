using MediatR;

namespace ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;

public record UpdateProductBasicInfoCommand(
    int ProductId,
    string Name,
    string? MainImageUrl,
    string? Description,
    bool IsActive) : IRequest;