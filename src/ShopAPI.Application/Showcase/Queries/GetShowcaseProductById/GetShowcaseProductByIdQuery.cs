using MediatR;
using ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;

public record GetShowcaseProductByIdQuery(int ProductId) : IRequest<ShowcaseProductDetailDto>;
