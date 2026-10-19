using MediatR;
using ShopAPI.Application.Products.Dtos;

namespace ShopAPI.Application.Products.Commands.SetProductPrice;

public record SetProductPriceCommand(
    int ProductId,
    MoneyInputDto? Price,
    uint RowVersion) : IRequest;
