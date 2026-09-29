using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Products.Queries.GetProductsList;

public class GetProductsListHandler
    : IRequestHandler<GetProductsListQuery, PagedResult<ProductListItemDto>>
{
    private readonly IProductRepository _products;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public GetProductsListHandler(
        IProductRepository products,
        IImageUrlBuilder imageUrlBuilder)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    public async Task<PagedResult<ProductListItemDto>> Handle(
        GetProductsListQuery request,
        CancellationToken ct)
    {
        var paged = await _products.GetPagedAsync(
            request.CategoryId,
            request.Search,
            request.IsActive,
            request.Page,
            request.PageSize,
            ct);

        var items = paged.Items
            .Select(p => new ProductListItemDto(
                p.Id,
                p.Name.Value,
                p.MainImage is not null
                    ? _imageUrlBuilder.BuildUrl(p.MainImage.Value)
                    : null,
                p.Price?.Value,
                p.Price?.Currency,
                p.Quantity?.Value,
                p.IsActive,
                p.CategoryId))
            .ToList();

        return new PagedResult<ProductListItemDto>(items, paged.TotalCount);
    }
}