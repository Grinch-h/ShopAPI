using MediatR;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;

public record GetShowcaseProductsQuery(
    int CategoryId,
    int Page = 1,
    int PageSize = 20,
    IReadOnlyList<AttributeFilter>? Filters = null,
    AttributeSort? Sort = null)
    : IRequest<PagedResult<ShowcaseProductListItemDto>>;
