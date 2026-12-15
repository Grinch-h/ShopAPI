using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Showcase.Services;

// Область каталога: корневая категория, её поддерево и доступные атрибуты.
public record CatalogScope(
    Category Category,
    IReadOnlyList<Category> Subtree,
    IReadOnlyDictionary<int, CategoryAttribute> Attributes);

// Единая точка определения видимости категорий и набора доступных атрибутов
// для витрины и административного каталога.
public class ShowcaseCatalogService
{
    private readonly ICategoryRepository _categories;
    private readonly ICategoryAttributeRepository _attributes;

    public ShowcaseCatalogService(
        ICategoryRepository categories,
        ICategoryAttributeRepository attributes)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
    }

    public async Task<bool> IsVisibleAsync(Category category, CancellationToken ct)
    {
        if (!category.IsActive)
            return false;

        if (category.ParentPath.Count == 0)
            return true;

        var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
        return ancestors.Count == category.ParentPath.Count && ancestors.All(a => a.IsActive);
    }

    public async Task<Category> GetVisibleCategoryOrThrowAsync(int categoryId, CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(categoryId, ct)
            ?? throw NotFound(categoryId);

        if (!await IsVisibleAsync(category, ct))
            throw NotFound(categoryId);

        return category;
    }

    // includeInactive = true используется админкой: там видны и выключенные категории,
    // товары и атрибуты. Для витрины includeInactive = false.
    public async Task<CatalogScope> GetScopeAsync(
        int categoryId,
        bool includeInactive,
        CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(categoryId, ct)
            ?? throw NotFound(categoryId);

        if (!includeInactive && !await IsVisibleAsync(category, ct))
            throw NotFound(categoryId);

        var subtree = await GetSubtreeAsync(category, includeInactive, ct);
        var attributeIds = new HashSet<int>();

        foreach (var node in subtree)
            foreach (var attributeId in node.AttributeIds)
                attributeIds.Add(attributeId);

        if (category.ParentPath.Count > 0)
        {
            var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
            foreach (var ancestor in ancestors)
                foreach (var attributeId in ancestor.AttributeIds)
                    attributeIds.Add(attributeId);
        }

        IReadOnlyDictionary<int, CategoryAttribute> attributes =
            new Dictionary<int, CategoryAttribute>();

        if (attributeIds.Count > 0)
        {
            var loaded = await _attributes.GetByIdsAsync(attributeIds.ToList(), ct);
            attributes = loaded
                .Where(a => includeInactive || a.IsActive)
                .ToDictionary(a => a.Id);
        }

        return new CatalogScope(category, subtree, attributes);
    }

    private async Task<IReadOnlyList<Category>> GetSubtreeAsync(
        Category root,
        bool includeInactive,
        CancellationToken ct)
    {
        var all = (await _categories.GetAllAsync(ct)).OrderBy(c => c.Id).ToList();
        var result = new List<Category> { root };
        var visited = new HashSet<int> { root.Id };
        var queue = new Queue<int>();
        queue.Enqueue(root.Id);

        while (queue.Count > 0)
        {
            var parentId = queue.Dequeue();

            foreach (var child in all.Where(c => c.ParentCategoryId == parentId))
            {
                if (!includeInactive && !child.IsActive)
                    continue;

                if (!visited.Add(child.Id))
                    continue;

                result.Add(child);
                queue.Enqueue(child.Id);
            }
        }

        return result;
    }

    private static ScenarioException NotFound(int categoryId)
        => new($"Категория с id {categoryId} не найдена", "Category.NotFound");
}
