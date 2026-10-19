using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Policies;

public class CategoryPolicy
{
    private const int MaxDepth = 10;

    private readonly ICategoryRepository _categories;
    private readonly IProductRepository _products;

    public CategoryPolicy(ICategoryRepository categories, IProductRepository products)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _products = products ?? throw new ArgumentNullException(nameof(products));
    }

    public async Task EnsureExistsAsync(int categoryId, CancellationToken ct)
    {
        if (categoryId <= 0)
            throw new DomainException("CategoryId должен быть положительным", "Category.InvalidId");

        if (!await _categories.ExistsAsync(categoryId, ct))
            throw new DomainException(
                $"Категория с id {categoryId} не найдена",
                "Category.NotFound");
    }

    public async Task EnsureIsLeafAsync(int categoryId, CancellationToken ct)
    {
        await EnsureExistsAsync(categoryId, ct);

        if (await _categories.HasChildrenAsync(categoryId, ct))
            throw new DomainException(
                "Категория должна быть листовой",
                "Category.NotLeaf");
    }

    /// <summary>
    /// Проверка для сценария создания: родитель должен быть листовым по товарам.
    /// </summary>
    public async Task EnsureParentHasNoProductsAsync(int parentId, CancellationToken ct)
    {
        if (await _products.HasProductsInCategoryAsync(parentId, ct))
            throw new DomainException(
                "Родительская категория не должна содержать товаров",
                "Category.ParentHasProducts");
    }

    /// <summary>
    /// Проверка для сценария удаления: у категории не должно быть ни детей, ни товаров.
    /// </summary>
    public async Task EnsureCategoryIsEmptyAsync(int categoryId, CancellationToken ct)
    {
        if (await _categories.HasChildrenAsync(categoryId, ct))
            throw new DomainException(
                "Нельзя удалить категорию: у неё есть дочерние категории",
                "Category.HasChildren");

        if (await _products.HasProductsInCategoryAsync(categoryId, ct))
            throw new DomainException(
                "Нельзя удалить категорию: в ней есть товары",
                "Category.HasProducts");
    }

    public async Task EnsureDepthAllowedAsync(int? parentId, CancellationToken ct)
    {
        if (parentId is null)
            return;

        var parent = await _categories.GetByIdAsync(parentId.Value, ct)
            ?? throw new DomainException(
                $"Родительская категория с id {parentId} не найдена",
                "Category.ParentNotFound");

        if (parent.ParentPath.Count + 2 > MaxDepth)
            throw new DomainException(
                "Максимальная глубина вложенности — 10",
                "Category.MaxDepthExceeded");
    }

    public async Task EnsureAttributesUniqueInTreeAsync(
        Category category,
        IReadOnlyList<int> candidateAttributeIds,
        CancellationToken ct)
    {
        if (category is null) throw new ArgumentNullException(nameof(category));
        if (candidateAttributeIds is null) throw new ArgumentNullException(nameof(candidateAttributeIds));

        if (candidateAttributeIds.Count == 0)
            return;

        var forbidden = new HashSet<int>();

        if (category.ParentPath.Count > 0)
        {
            var ancestors = await _categories.GetByIdsAsync(category.ParentPath, ct);
            foreach (var ancestor in ancestors)
                foreach (var attrId in ancestor.AttributeIds)
                    forbidden.Add(attrId);
        }

        if (category.Id > 0)
        {
            var descendants = await _categories.GetDescendantsAsync(category.Id, ct);
            foreach (var descendant in descendants)
                foreach (var attrId in descendant.AttributeIds)
                    forbidden.Add(attrId);
        }

        foreach (var attrId in candidateAttributeIds)
        {
            if (forbidden.Contains(attrId))
                throw new DomainException(
                    $"Атрибут {attrId} уже используется в дереве категории",
                    "Category.AttributeDuplicateInTree");
        }
    }
}