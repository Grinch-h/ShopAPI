using MediatR;

namespace ShopAPI.Application.Products.Commands.DeleteProduct;

public record DeleteProductCommand(int ProductId) : IRequest;
