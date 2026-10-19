using MediatR;

namespace ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;

public record UpdateProductBasicInfoCommand(
    int ProductId,
    string Name,
    string? MainImageKey,
    string? Description,
    bool IsActive,
    uint RowVersion) : IRequest;
