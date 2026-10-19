using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Categories.Queries.GetCategoryById;

public class GetCategoryByIdHandler
    : IRequestHandler<GetCategoryByIdQuery, CategoryDetailDto>
{
    private readonly ICategoryRepository _categories;
    private readonly ICategoryAttributeRepository _attributes;
    private readonly IImageUrlBuilder _imageUrlBuilder;

    public GetCategoryByIdHandler(
        ICategoryRepository categories,
        ICategoryAttributeRepository attributes,
        IImageUrlBuilder imageUrlBuilder)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _imageUrlBuilder = imageUrlBuilder ?? throw new ArgumentNullException(nameof(imageUrlBuilder));
    }

    public async Task<CategoryDetailDto> Handle(
        GetCategoryByIdQuery request,
        CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(request.CategoryId, ct)
            ?? throw new ScenarioException(
                $"Категория с id {request.CategoryId} не найдена",
                "Category.NotFound");

        var ancestors = await LoadAncestorsAsync(category, ct);

        var breadcrumbs = BuildBreadcrumbs(category, ancestors);
        var attributes = await BuildAttributesAsync(category, ancestors, ct);

        return new CategoryDetailDto(
            category.Id,
            category.Name.Value,
            category.Image is not null
                ? _imageUrlBuilder.BuildUrl(category.Image.Value)
                : null,
            category.IsActive,
            category.ParentCategoryId,
            attributes,
            breadcrumbs,
            category.RowVersion);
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

    private static IReadOnlyList<CategoryBreadcrumbDto> BuildBreadcrumbs(
        Category category,
        IReadOnlyDictionary<int, Category> ancestors)
    {
        var breadcrumbs = new List<CategoryBreadcrumbDto>();

        foreach (var ancestorId in category.ParentPath)
        {
            if (!ancestors.TryGetValue(ancestorId, out var ancestor))
                throw new TechnicalException(
                    $"Категория {category.Id} ссылается на несуществующего предка {ancestorId}",
                    "Category.OrphanedCategory");

            breadcrumbs.Add(new CategoryBreadcrumbDto(ancestor.Id, ancestor.Name.Value));
        }

        breadcrumbs.Add(new CategoryBreadcrumbDto(category.Id, category.Name.Value));

        return breadcrumbs;
    }

    private async Task<IReadOnlyList<CategoryAttributeInfoDto>> BuildAttributesAsync(
        Category category,
        IReadOnlyDictionary<int, Category> ancestors,
        CancellationToken ct)
    {
        var ownIds = category.AttributeIds.ToHashSet();
        var allIds = new HashSet<int>(ownIds);

        foreach (var ancestor in ancestors.Values)
            foreach (var attrId in ancestor.AttributeIds)
                allIds.Add(attrId);

        if (allIds.Count == 0)
            return Array.Empty<CategoryAttributeInfoDto>();

        var loaded = await _attributes.GetByIdsAsync(allIds.ToList(), ct);

        return loaded
            .OrderBy(a => a.Name.Value)
            .Select(a => new CategoryAttributeInfoDto(
                a.Id,
                a.Name.Value,
                a.ValueType.Value,
                a.Unit?.Value,
                a.IsActive,
                ownIds.Contains(a.Id)))
            .ToList();
    }
}