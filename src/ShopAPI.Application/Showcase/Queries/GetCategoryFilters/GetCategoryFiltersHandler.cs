using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Application.Showcase.Services;

namespace ShopAPI.Application.Showcase.Queries.GetCategoryFilters;

// Описание фильтров для категории. Для витрины берутся только активные категории,
// товары и атрибуты; для админки можно запросить includeInactive = true.
public record GetCategoryFiltersQuery(int CategoryId, bool IncludeInactive = false)
    : IRequest<IReadOnlyList<AttributeFilterDescriptor>>;

public class GetCategoryFiltersHandler
    : IRequestHandler<GetCategoryFiltersQuery, IReadOnlyList<AttributeFilterDescriptor>>
{
    private readonly IProductAttributeFilterRepository _filterRepository;
    private readonly ShowcaseCatalogService _catalog;

    public GetCategoryFiltersHandler(
        IProductAttributeFilterRepository filterRepository,
        ShowcaseCatalogService catalog)
    {
        _filterRepository = filterRepository ?? throw new ArgumentNullException(nameof(filterRepository));
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public async Task<IReadOnlyList<AttributeFilterDescriptor>> Handle(
        GetCategoryFiltersQuery request,
        CancellationToken ct)
    {
        var scope = await _catalog.GetScopeAsync(request.CategoryId, request.IncludeInactive, ct);

        if (scope.Attributes.Count == 0)
            return Array.Empty<AttributeFilterDescriptor>();

        var categoryIds = scope.Subtree.Select(c => c.Id).ToList();
        var attributeIds = scope.Attributes.Keys.ToList();

        var descriptors = await _filterRepository.GetFilterDescriptorsAsync(
            categoryIds,
            attributeIds,
            request.IncludeInactive,
            ct);

        // Репозиторий возвращает только существующие атрибуты; на всякий случай
        // добавляем пустые описания для остальных, чтобы UI не терял поля.
        var byId = descriptors.ToDictionary(d => d.AttributeId);

        return scope.Attributes.Values
            .OrderBy(a => a.Name.Value)
            .Select(a => byId.TryGetValue(a.Id, out var descriptor)
                ? descriptor
                : new AttributeFilterDescriptor(
                    a.Id,
                    a.Name.Value,
                    a.ValueType.Value,
                    a.Unit?.Value,
                    Array.Empty<AttributeFilterOption>(),
                    null,
                    null,
                    false,
                    false))
            .ToList();
    }
}
