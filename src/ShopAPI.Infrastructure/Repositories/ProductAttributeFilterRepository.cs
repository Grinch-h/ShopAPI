using Microsoft.EntityFrameworkCore;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Products;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

// Фильтрация и сортировка по значениям атрибутов средствами EF Core LINQ.
// Специально не используется сырой SQL: значения атрибутов — часть модели,
// а owned-маппинг Text/Decimal позволяет EF строить предикаты по value_text/value_decimal.
public class ProductAttributeFilterRepository : IProductAttributeFilterRepository
{
    private readonly ShopDbContext _context;

    public ProductAttributeFilterRepository(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<(IReadOnlyList<int> ProductIds, int TotalCount)> FilterProductIdsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<AttributeFilter> filters,
        AttributeSort? sort,
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return (Array.Empty<int>(), 0);

        var query = _context.Products
            .AsNoTracking()
            .Where(p => categoryIds.Contains(p.CategoryId));

        if (!includeInactive)
            query = query.Where(p => p.IsActive);

        foreach (var filter in filters)
        {
            switch (filter.Kind)
            {
                case AttributeFilterKind.Text:
                {
                    var text = filter.TextValue!.Trim();
                    query = query.Where(p => p.AttributeValues
                        .OfType<TextAttributeValue>()
                        .Any(v => v.AttributeId == filter.AttributeId
                            && v.Value != null
                            && v.Value.Value == text));
                    break;
                }

                case AttributeFilterKind.Decimal:
                {
                    var min = filter.Min;
                    var max = filter.Max;
                    query = query.Where(p => p.AttributeValues
                        .OfType<DecimalAttributeValue>()
                        .Any(v => v.AttributeId == filter.AttributeId
                            && v.Value != null
                            && (min == null || v.Value.Value >= min.Value)
                            && (max == null || v.Value.Value <= max.Value)));
                    break;
                }

                case AttributeFilterKind.Bool:
                {
                    var flag = filter.BoolValue!.Value;
                    query = query.Where(p => p.AttributeValues
                        .OfType<BoolAttributeValue>()
                        .Any(v => v.AttributeId == filter.AttributeId && v.Value == flag));
                    break;
                }
            }
        }

        var totalCount = await query.CountAsync(ct);

        var ordered = ApplySort(query, sort);

        var productIds = await ordered
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => p.Id)
            .ToListAsync(ct);

        return (productIds, totalCount);
    }

    public async Task<IReadOnlyList<AttributeFilterDescriptor>> GetFilterDescriptorsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<int> attributeIds,
        bool includeInactive,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0 || attributeIds.Count == 0)
            return Array.Empty<AttributeFilterDescriptor>();

        var attributesQuery = _context.CategoryAttributes
            .AsNoTracking()
            .Where(a => attributeIds.Contains(a.Id));

        if (!includeInactive)
            attributesQuery = attributesQuery.Where(a => a.IsActive);

        var attributes = await attributesQuery.ToListAsync(ct);

        if (attributes.Count == 0)
            return Array.Empty<AttributeFilterDescriptor>();

        var productsQuery = _context.Products
            .AsNoTracking()
            .Where(p => categoryIds.Contains(p.CategoryId));

        if (!includeInactive)
            productsQuery = productsQuery.Where(p => p.IsActive);

        var textRows = await productsQuery
            .SelectMany(p => p.AttributeValues.OfType<TextAttributeValue>())
            .Where(v => attributeIds.Contains(v.AttributeId) && v.Value != null)
            .Select(v => new { v.AttributeId, Value = v.Value!.Value })
            .ToListAsync(ct);

        var decimalRows = await productsQuery
            .SelectMany(p => p.AttributeValues.OfType<DecimalAttributeValue>())
            .Where(v => attributeIds.Contains(v.AttributeId) && v.Value != null)
            .Select(v => new { v.AttributeId, Value = v.Value!.Value })
            .ToListAsync(ct);

        var boolRows = await productsQuery
            .SelectMany(p => p.AttributeValues.OfType<BoolAttributeValue>())
            .Where(v => attributeIds.Contains(v.AttributeId) && v.Value != null)
            .Select(v => new { v.AttributeId, Value = v.Value })
            .ToListAsync(ct);

        var textByAttribute = textRows
            .GroupBy(r => r.AttributeId)
            .ToDictionary(
                g => g.Key,
                g => g.GroupBy(r => r.Value)
                    .Select(v => new AttributeFilterOption(v.Key, v.Count()))
                    .OrderBy(v => v.Value)
                    .ToList());

        var decimalByAttribute = decimalRows
            .GroupBy(r => r.AttributeId)
            .ToDictionary(
                g => g.Key,
                g => (Min: (decimal?)g.Min(r => r.Value), Max: (decimal?)g.Max(r => r.Value)));

        var boolByAttribute = boolRows
            .GroupBy(r => r.AttributeId)
            .ToDictionary(
                g => g.Key,
                g => (HasTrue: g.Any(r => r.Value == true), HasFalse: g.Any(r => r.Value == false)));

        return attributes
            .OrderBy(a => a.Name.Value)
            .Select(a =>
            {
                var textOptions = textByAttribute.GetValueOrDefault(a.Id) ?? new List<AttributeFilterOption>();
                var range = decimalByAttribute.GetValueOrDefault(a.Id);
                var flags = boolByAttribute.GetValueOrDefault(a.Id);

                return new AttributeFilterDescriptor(
                    a.Id,
                    a.Name.Value,
                    a.ValueType.Value,
                    a.Unit?.Value,
                    textOptions,
                    range.Min,
                    range.Max,
                    flags.HasTrue,
                    flags.HasFalse);
            })
            .ToList();
    }

    private static IQueryable<Product> ApplySort(IQueryable<Product> query, AttributeSort? sort)
    {
        if (sort is null)
            return query.OrderBy(p => p.Id);

        var attributeId = sort.AttributeId;

        if (sort.Descending)
        {
            return query
                .OrderBy(p => p.AttributeValues
                    .OfType<DecimalAttributeValue>()
                    .Where(v => v.AttributeId == attributeId)
                    .Select(v => v.Value != null ? v.Value.Value : (decimal?)null)
                    .FirstOrDefault() == null)
                .ThenByDescending(p => p.AttributeValues
                    .OfType<DecimalAttributeValue>()
                    .Where(v => v.AttributeId == attributeId)
                    .Select(v => v.Value != null ? v.Value.Value : (decimal?)null)
                    .FirstOrDefault())
                .ThenBy(p => p.Id);
        }

        return query
            .OrderBy(p => p.AttributeValues
                .OfType<DecimalAttributeValue>()
                .Where(v => v.AttributeId == attributeId)
                .Select(v => v.Value != null ? v.Value.Value : (decimal?)null)
                .FirstOrDefault() == null)
            .ThenBy(p => p.AttributeValues
                .OfType<DecimalAttributeValue>()
                .Where(v => v.AttributeId == attributeId)
                .Select(v => v.Value != null ? v.Value.Value : (decimal?)null)
                .FirstOrDefault())
            .ThenBy(p => p.Id);
    }
}
