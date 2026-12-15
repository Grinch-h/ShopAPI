using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Showcase.Services;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;

// Карточка товара витрины. Неактивные товары, товары в неактивных категориях
// и неактивные атрибуты в ответ не попадают — на скрытый товар отвечаем 404.
public class GetShowcaseProductByIdHandler
    : IRequestHandler<GetShowcaseProductByIdQuery, ShowcaseProductDetailDto>
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ICategoryAttributeRepository _attributes;
    private readonly IImageUrlBuilder _imageUrlBuilder;
    private readonly ITenantService _tenantService;
    private readonly ShowcaseCatalogService _catalog;

    public GetShowcaseProductByIdHandler(
        IProductRepository products,
        ICategoryRepository categories,
        ICategoryAttributeRepository attributes,
        IImageUrlBuilder imageUrlBuilder,
        ITenantService tenantService,
        ShowcaseCatalogService catalog)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
        _tenantService = tenantService ?? throw new ArgumentNullException(nameof(tenantService));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public async Task<ShowcaseProductDetailDto> Handle(
        GetShowcaseProductByIdQuery request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct);
        if (product is null || !product.IsActive)
            throw NotFound(request.ProductId);

        var category = await _categories.GetByIdAsync(product.CategoryId, ct);
        if (category is null || !await _catalog.IsVisibleAsync(category, ct))
            throw NotFound(request.ProductId);

        var ancestors = await LoadAncestorsAsync(category, ct);
        var isQuantityTracked = await _tenantService.IsQuantityTrackedAsync(ct);
        var isShowcase = await _tenantService.IsShowcaseAsync(ct);

        var attributeValues = await BuildAttributeValuesAsync(product, ct);

        var images = product.AdditionalImages
            .OrderBy(i => i.Order)
            .Select(i => _imageUrlBuilder.BuildUrl(i.Image.Value))
            .ToList();

        var breadcrumbs = category.ParentPath
            .Select(id => ancestors[id])
            .Select(a => new BreadcrumbItemDto(a.Id, a.Name.Value))
            .Append(new BreadcrumbItemDto(category.Id, category.Name.Value))
            .ToList();

        return new ShowcaseProductDetailDto(
            product.Id,
            product.Name.Value,
            product.Description?.Value,
            product.MainImage is not null ? _imageUrlBuilder.BuildUrl(product.MainImage.Value) : null,
            images,
            isShowcase ? null : product.Price?.Value,
            isShowcase ? null : product.Price?.Currency,
            isQuantityTracked && product.Quantity?.Value > 0,
            new CategoryRefDto(category.Id, category.Name.Value),
            breadcrumbs,
            attributeValues);
    }

    private static ScenarioException NotFound(int productId)
        => new($"Товар с id {productId} не найден", "Product.NotFound");

    private async Task<IReadOnlyDictionary<int, Domain.Categories.Category>> LoadAncestorsAsync(
        Domain.Categories.Category category,
        CancellationToken ct)
    {
        if (category.ParentPath.Count == 0)
            return new Dictionary<int, Domain.Categories.Category>();

        var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
        return ancestors.ToDictionary(a => a.Id, a => a);
    }

    private async Task<IReadOnlyList<ShowcaseProductAttributeDto>> BuildAttributeValuesAsync(
        Domain.Products.Product product,
        CancellationToken ct)
    {
        if (product.AttributeValues.Count == 0)
            return Array.Empty<ShowcaseProductAttributeDto>();

        var attributeIds = product.AttributeValues.Select(v => v.AttributeId).Distinct().ToList();
        var loaded = await _attributes.GetByIdsAsync(attributeIds, ct);
        var attributesById = loaded.Where(a => a.IsActive).ToDictionary(a => a.Id);

        var result = new List<ShowcaseProductAttributeDto>();

        foreach (var value in product.AttributeValues)
        {
            if (!attributesById.TryGetValue(value.AttributeId, out var attribute) || !value.HasValue)
                continue;

            var raw = value.GetRawValue();

            var text = raw switch
            {
                string s => s,
                decimal d => d.ToString(System.Globalization.CultureInfo.InvariantCulture),
                bool b => b ? "true" : "false",
                _ => null,
            };

            result.Add(new ShowcaseProductAttributeDto(
                attribute.Name.Value,
                attribute.ValueType.Value,
                attribute.Unit?.Value,
                text));
        }

        return result.OrderBy(a => a.Name).ToList();
    }
}
