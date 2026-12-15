using MediatR;

namespace ShopAPI.Application.Products.Commands.RemoveProductAdditionalImage;

public record RemoveProductAdditionalImageCommand(
    int ProductId,
    int ImageId,
    uint RowVersion) : IRequest;