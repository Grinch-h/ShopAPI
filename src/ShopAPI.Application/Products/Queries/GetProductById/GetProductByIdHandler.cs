using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Queries.GetProductById;

public class GetProductByIdHandler
    : IRequestHandler<GetProductByIdQuery, ProductDetailDto>
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly ICategoryAttributeRepository _attributes;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public GetProductByIdHandler(
        IProductRepository products,
        ICategoryRepository categories,
        ICategoryAttributeRepository attributes,
        IImageUrlBuilder imageUrlBuilder)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    public async Task<ProductDetailDto> Handle(
        GetProductByIdQuery request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        var category = await _categories.GetByIdAsync(product.CategoryId, ct)
            ?? throw new TechnicalException(
                $"Продукт {product.Id} ссылается на несуществующую категорию {product.CategoryId}",
                "Product.OrphanedCategory");

        var ancestors = await LoadAncestorsAsync(category, ct);
        var breadcrumbs = BuildBreadcrumbs(category, ancestors);

        var attributeValues = await BuildAttributeValuesAsync(product, ct);

        var images = product.AdditionalImages
            .OrderBy(i => i.Order)
            .Select(i => new ProductImageDto(
                i.Id,
                _imageUrlBuilder.BuildUrl(i.Image.Value),
                i.Order))
            .ToList();

        return new ProductDetailDto(
            product.Id,
            product.Name.Value,
            product.MainImage is not null
                ? _imageUrlBuilder.BuildUrl(product.MainImage.Value)
                : null,
            product.Price?.Value,
            product.Price?.Currency,
            product.Quantity?.Value,
            product.Description?.Value,
            product.IsActive,
            product.CategoryId,
            category.Name.Value,
            images,
            attributeValues,
            breadcrumbs,
            product.RowVersion);
    }

    private async Task<IReadOnlyDictionary<int, Category>> LoadAncestorsAsync(
        Category category,
        CancellationToken ct)
    {
        if (category.ParentPath.Count == 0)
            return new Dictionary<int, Category>();

        var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
        return ancestors.ToDictionary(a => a.Id);
    }

    private static IReadOnlyList<ProductBreadcrumbDto> BuildBreadcrumbs(
        Category category,
        IReadOnlyDictionary<int, Category> ancestors)
    {
        var breadcrumbs = new List<ProductBreadcrumbDto>();

        foreach (var ancestorId in category.ParentPath)
        {
            if (!ancestors.TryGetValue(ancestorId, out var ancestor))
                throw new TechnicalException(
                    $"Категория {category.Id} ссылается на несуществующего предка {ancestorId}",
                    "Category.OrphanedCategory");

            breadcrumbs.Add(new ProductBreadcrumbDto(ancestor.Id, ancestor.Name.Value));
        }

        breadcrumbs.Add(new ProductBreadcrumbDto(category.Id, category.Name.Value));

        return breadcrumbs;
    }

    private async Task<IReadOnlyList<ProductAttributeValueDto>> BuildAttributeValuesAsync(
        Domain.Products.Product product,
        CancellationToken ct)
    {
        if (product.AttributeValues.Count == 0)
            return Array.Empty<ProductAttributeValueDto>();

        var attributeIds = product.AttributeValues
            .Select(v => v.AttributeId)
            .Distinct()
            .ToList();

        var loaded = await _attributes.GetByIdsAsync(attributeIds, ct);
        var attributesById = loaded.ToDictionary(a => a.Id);

        var result = new List<ProductAttributeValueDto>(product.AttributeValues.Count);

        foreach (var value in product.AttributeValues)
        {
            if (!attributesById.TryGetValue(value.AttributeId, out var attribute))
                throw new TechnicalException(
                    $"Продукт {product.Id} ссылается на несуществующий атрибут {value.AttributeId}",
                    "Product.OrphanedAttribute");

            string? textValue = null;
            decimal? decimalValue = null;
            bool? boolValue = null;

            switch (value)
            {
                case TextAttributeValue t:
                    textValue = t.Value?.Value;
                    break;
                case DecimalAttributeValue d:
                    decimalValue = d.Value?.Value;
                    break;
                case BoolAttributeValue b:
                    boolValue = b.Value;
                    break;
            }

            result.Add(new ProductAttributeValueDto(
                value.AttributeId,
                attribute.Name.Value,
                value.ValueType.Value,
                attribute.Unit?.Value,
                attribute.IsActive,
                textValue,
                decimalValue,
                boolValue));
        }

        return result
            .OrderBy(v => v.AttributeName)
            .ToList();
    }
}