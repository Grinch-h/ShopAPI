using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;

// Товары витрины для категории. В выборку попадают только активные товары
// активной категории и её видимых подкатегорий. Фильтры и сортировка
// проверяются по атрибутам категории.
public class GetShowcaseProductsHandler
    : IRequestHandler<GetShowcaseProductsQuery, PagedResult<ShowcaseProductListItemDto>>
{
    private readonly IProductRepository _products;
    private readonly IProductAttributeFilterRepository _attributeFilters;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ITenantService _tenantService;
    private readonly ShowcaseCatalogService _catalog;

    public GetShowcaseProductsHandler(
        IProductRepository products,
        IProductAttributeFilterRepository attributeFilters,
        IImageUrlBuilder imageUrlBuilder,
        ITenantService tenantService,
        ShowcaseCatalogService catalog)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _attributeFilters = attributeFilters ?? throw new ArgumentNullException(nameof(attributeFilters));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public async Task<PagedResult<ShowcaseProductListItemDto>> Handle(
        GetShowcaseProductsQuery request,
        CancellationToken ct)
    {
        var scope = await _catalog.GetScopeAsync(request.CategoryId, includeInactive: false, ct);
        var isQuantityTracked = await _tenantService.IsQuantityTrackedAsync(ct);

        var filters = request.Filters ?? Array.Empty<AttributeFilter>();
        AttributeFilterValidation.EnsureValid(filters, request.Sort, scope.Attributes);

        var categoryIds = scope.Subtree.Select(c => c.Id).ToList();

        if (filters.Count > 0 || request.Sort is not null)
        {
            var filtered = await _attributeFilters.FilterProductIdsAsync(
                categoryIds,
                filters,
                request.Sort,
                request.Page,
                request.PageSize,
                includeInactive: false,
                ct);

            var products = await _products.GetByIdsAsync(filtered.ProductIds, ct);
            var byId = products.ToDictionary(p => p.Id);

            var items = filtered.ProductIds
                .Select(id => byId.TryGetValue(id, out var product) ? product : null)
                .Where(p => p is not null)
                .Select(p => Map(p!, isQuantityTracked))
                .ToList();

            return new PagedResult<ShowcaseProductListItemDto>(items, filtered.TotalCount);
        }
        else
        {
            var paged = await _products.GetPagedByCategoryIdsAsync(
                categoryIds,
                isActive: true,
                search: null,
                request.Page,
                request.PageSize,
                ct);

            var items = paged.Items.Select(p => Map(p, isQuantityTracked)).ToList();

            return new PagedResult<ShowcaseProductListItemDto>(items, paged.TotalCount);
        }
    }

    private ShowcaseProductListItemDto Map(Domain.Products.Product product, bool isQuantityTracked)
        => new(
            product.Id,
            product.Name.Value,
            product.MainImage is not null ? _imageUrlBuilder.BuildUrl(product.MainImage.Value) : null,
            product.Price?.Value,
            product.Price?.Currency,
            isQuantityTracked && product.Quantity?.Value > 0);
}
