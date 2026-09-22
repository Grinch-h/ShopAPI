using MediatR;

namespace ShopAPI.Application.Products.Queries.GetProductById;

public record GetProductByIdQuery(int ProductId) : IRequest<ProductDetailDto>;