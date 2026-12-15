using MediatR;
using ShopAPI.Application.Products.Queries.GetProductsList;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Products.Queries.GetCatalogProducts;

// Админский каталог: товары категории и её подкатегорий, включая выключенные.
// Фильтры и сортировка работают по всем товарам, а не только по активным.
public record GetCatalogProductsQuery(
    int CategoryId,
    int Page = 1,
    int PageSize = 60,
    IReadOnlyList<AttributeFilter>? Filters = null,
    AttributeSort? Sort = null)
    : IRequest<PagedResult<ProductListItemDto>>;
