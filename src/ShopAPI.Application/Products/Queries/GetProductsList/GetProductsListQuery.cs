using MediatR;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Products.Queries.GetProductsList;

public record GetProductsListQuery(
    int? CategoryId,
    string? Search,
    bool? IsActive,
    int Page,
    int PageSize) : IRequest<PagedResult<ProductListItemDto>>;