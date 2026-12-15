using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Products.Queries.GetProductsList;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Products.Queries.GetCatalogProducts;

public class GetCatalogProductsHandler
    : IRequestHandler<GetCatalogProductsQuery, PagedResult<ProductListItemDto>>
{
    private readonly IProductRepository _products;
    private readonly IProductAttributeFilterRepository _attributeFilters;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ShowcaseCatalogService _catalog;

    public GetCatalogProductsHandler(
        IProductRepository products,
        IProductAttributeFilterRepository attributeFilters,
        IImageUrlBuilder imageUrlBuilder,
        ShowcaseCatalogService catalog)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _attributeFilters = attributeFilters ?? throw new ArgumentNullException(nameof(attributeFilters));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public async Task<PagedResult<ProductListItemDto>> Handle(
        GetCatalogProductsQuery request,
        CancellationToken ct)
    {
        var scope = await _catalog.GetScopeAsync(request.CategoryId, includeInactive: true, ct);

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
                includeInactive: true,
                ct);

            var products = await _products.GetByIdsAsync(filtered.ProductIds, ct);
            var byId = products.ToDictionary(p => p.Id);

            var items = filtered.ProductIds
                .Select(id => byId.TryGetValue(id, out var product) ? product : null)
                .Where(p => p is not null)
                .Select(p => Map(p!))
                .ToList();

            return new PagedResult<ProductListItemDto>(items, filtered.TotalCount);
        }
        else
        {
            var paged = await _products.GetPagedByCategoryIdsAsync(
                categoryIds,
                isActive: null,
                search: null,
                request.Page,
                request.PageSize,
                ct);

            return new PagedResult<ProductListItemDto>(
                paged.Items.Select(Map).ToList(),
                paged.TotalCount);
        }
    }

    private ProductListItemDto Map(Domain.Products.Product product)
        => new(
            product.Id,
            product.Name.Value,
            product.MainImage is not null ? _imageUrlBuilder.BuildUrl(product.MainImage.Value) : null,
            product.Price?.Value,
            product.Price?.Currency,
            product.Quantity?.Value,
            product.IsActive,
            product.CategoryId);
}
