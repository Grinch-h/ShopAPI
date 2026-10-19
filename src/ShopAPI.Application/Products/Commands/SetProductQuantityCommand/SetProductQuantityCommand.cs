using MediatR;

namespace ShopAPI.Application.Products.Commands.SetProductQuantity;

public record SetProductQuantityCommand(
    int ProductId,
    int? Quantity,
    uint RowVersion) : IRequest;
