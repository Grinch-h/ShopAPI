using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Categories.Queries.GetCategoryAttributeIds;

public class GetCategoryAttributeIdsHandler
    : IRequestHandler<GetCategoryAttributeIdsQuery, IReadOnlyList<CategoryTreeAttributeDto>>
{
    private readonly ICategoryRepository _categories;
    private readonly ICategoryAttributeRepository _attributes;

    public GetCategoryAttributeIdsHandler(
        ICategoryRepository categories,
        ICategoryAttributeRepository attributes)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
    }

    public async Task<IReadOnlyList<CategoryTreeAttributeDto>> Handle(
        GetCategoryAttributeIdsQuery request,
        CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(request.CategoryId, ct)
            ?? throw new ScenarioException(
                $"Категория с id {request.CategoryId} не найдена",
                "Category.NotFound");

        var attributeIds = new HashSet<int>(category.AttributeIds);

        if (category.ParentPath.Count > 0)
        {
            var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);

            foreach (var ancestor in ancestors)
                foreach (var attrId in ancestor.AttributeIds)
                    attributeIds.Add(attrId);
        }

        if (attributeIds.Count == 0)
            return Array.Empty<CategoryTreeAttributeDto>();

        var loaded = await _attributes.GetByIdsAsync(attributeIds.ToList(), ct);

        return loaded
            .OrderBy(a => a.Name.Value)
            .Select(a => new CategoryTreeAttributeDto(
                a.Id,
                a.Name.Value,
                a.ValueType.Value,
                a.Unit?.Value,
                a.IsActive))
            .ToList();
    }
}