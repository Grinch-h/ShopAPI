using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Policies;

public class AttributeValuePolicy
{
    private readonly ICategoryRepository _categories;

    public AttributeValuePolicy(ICategoryRepository categories)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
    }

    // Все AttributeId из items принадлежат дереву категории
    public async Task EnsureBelongToCategoryTreeAsync(
        int categoryId,
        IReadOnlyList<AttributeValueSyncItem> items,
        CancellationToken ct)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        if (items.Count == 0) return;

        var treeAttributeIds = await LoadTreeAttributeIdsAsync(categoryId, ct);

        foreach (var item in items)
        {
            if (!treeAttributeIds.Contains(item.AttributeId))
                throw new DomainException(
                    $"Атрибут {item.AttributeId} не принадлежит дереву категории {categoryId}",
                    "AttributeValue.NotInCategoryTree");
        }
    }

    // В items нет двух записей с одним AttributeId
    public void EnsureNoDuplicates(IReadOnlyList<AttributeValueSyncItem> items)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        if (items.Count <= 1) return;

        var seen = new HashSet<int>();
        foreach (var item in items)
        {
            if (!seen.Add(item.AttributeId))
                throw new DomainException(
                    $"Список содержит дубликаты AttributeId: {item.AttributeId}",
                    "AttributeValue.DuplicateAttributeId");
        }
    }

    // Все атрибуты дерева категории представлены в items
    public async Task EnsureAllTreeAttributesCoveredAsync(
        int categoryId,
        IReadOnlyList<AttributeValueSyncItem> items,
        CancellationToken ct)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));

        var treeAttributeIds = await LoadTreeAttributeIdsAsync(categoryId, ct);

        if (treeAttributeIds.Count == 0)
        {
            // У категории нет атрибутов в дереве — список должен быть пуст
            if (items.Count > 0)
                throw new DomainException(
                    $"У категории {categoryId} нет атрибутов, но переданы значения",
                    "AttributeValue.ExtraValuesForAttributeLessCategory");
            return;
        }

        var providedIds = items.Select(x => x.AttributeId).ToHashSet();

        var missing = treeAttributeIds.Where(id => !providedIds.Contains(id)).ToList();
        if (missing.Count > 0)
            throw new DomainException(
                $"Не переданы значения для атрибутов дерева категории: {string.Join(", ", missing)}",
                "AttributeValue.MissingValues");
    }

    // ===== Приватные =====

    private async Task<HashSet<int>> LoadTreeAttributeIdsAsync(int categoryId, CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(categoryId, ct)
            ?? throw new DomainException(
                $"Категория с id {categoryId} не найдена",
                "Category.NotFound");

        var ids = new HashSet<int>(category.AttributeIds);

        if (category.ParentPath.Count > 0)
        {
            var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
            foreach (var ancestor in ancestors)
                foreach (var attrId in ancestor.AttributeIds)
                    ids.Add(attrId);
        }

        return ids;
    }
}