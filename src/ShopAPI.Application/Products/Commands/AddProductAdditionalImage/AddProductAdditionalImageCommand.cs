using MediatR;

namespace ShopAPI.Application.Products.Commands.AddProductAdditionalImage;

public record AddProductAdditionalImageCommand(
    int ProductId,
    string ImageKey,
    uint RowVersion) : IRequest;