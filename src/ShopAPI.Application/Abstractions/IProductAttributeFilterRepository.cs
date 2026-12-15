using ShopAPI.Application.Showcase.Filters;

namespace ShopAPI.Application.Abstractions;

// Read-модель фильтрации и сортировки товаров по значениям атрибутов.
// Реализация обязана учитывать только переданные категории и, если includeInactive = false,
// только активные товары, атрибуты и их значения.
public interface IProductAttributeFilterRepository
{
    Task<(IReadOnlyList<int> ProductIds, int TotalCount)> FilterProductIdsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<AttributeFilter> filters,
        AttributeSort? sort,
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken ct);

    Task<IReadOnlyList<AttributeFilterDescriptor>> GetFilterDescriptorsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<int> attributeIds,
        bool includeInactive,
        CancellationToken ct);
}
