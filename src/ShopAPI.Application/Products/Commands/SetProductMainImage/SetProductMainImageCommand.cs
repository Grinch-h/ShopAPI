using MediatR;

namespace ShopAPI.Application.Products.Commands.SetProductMainImage;

public record SetProductMainImageCommand(
    int ProductId,
    string? ImageUrl) : IRequest;