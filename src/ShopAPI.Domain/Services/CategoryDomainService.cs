using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Categories.ValueObjects;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Policies;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Services;

public class CategoryDomainService
{
    private readonly ICategoryRepository _categories;
    private readonly IProductRepository _products;
    private readonly ICategoryAttributeRepository _attributes;
    private readonly CategoryPolicy _categoryPolicy;
    private readonly AttributePolicy _attributePolicy;

    public CategoryDomainService(
        ICategoryRepository categories,
        IProductRepository products,
        ICategoryAttributeRepository attributes,
        CategoryPolicy categoryPolicy,
        AttributePolicy attributePolicy)
    {
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _categoryPolicy = categoryPolicy ?? throw new ArgumentNullException(nameof(categoryPolicy));
        _attributePolicy = attributePolicy ?? throw new ArgumentNullException(nameof(attributePolicy));
    }

    public async Task<Category> CreateAsync(
        string name,
        string? imageUrl,
        bool isActive,
        int? parentCategoryId,
        IReadOnlyList<int> attributeIds,
        CancellationToken ct)
    {
        if (attributeIds is null)
            attributeIds = Array.Empty<int>();

        IReadOnlyList<int> parentPath = Array.Empty<int>();

        if (parentCategoryId is not null)
        {
            await _categoryPolicy.EnsureExistsAsync(parentCategoryId.Value, ct);
            await _categoryPolicy.EnsureHasNoProductsAsync(parentCategoryId.Value, ct);
            await _categoryPolicy.EnsureDepthAllowedAsync(parentCategoryId, ct);

            var parent = await _categories.GetByIdAsync(parentCategoryId.Value, ct)
                ?? throw new DomainException(
                    $"Родительская категория с id {parentCategoryId} не найдена",
                    "Category.ParentNotFound");

            var path = new List<int>(parent.ParentPath) { parent.Id };
            parentPath = path;
        }

        if (attributeIds.Count > 0)
            await _attributePolicy.EnsureAllExistAsync(attributeIds, ct);

        var category = Category.Create(
            name,
            imageUrl,
            isActive,
            parentCategoryId,
            parentPath,
            attributeIds);

        if (attributeIds.Count > 0)
            await _categoryPolicy.EnsureAttributesUniqueInTreeAsync(category, attributeIds, ct);

        await _categories.AddAsync(category, ct);

        return category;
    }

    public async Task UpdateBasicInfoAsync(
        int categoryId,
        string name,
        string? imageUrl,
        bool isActive,
        CancellationToken ct)
    {
        var category = await LoadOrThrowAsync(categoryId, ct);

        category.Rename(new CategoryName(name));

        if (imageUrl is null)
            category.RemoveImage();
        else
            category.SetImage(new Image(imageUrl));

        if (isActive)
            category.Activate();
        else
            category.Deactivate();
    }

    public async Task AddAttributeAsync(int categoryId, int attributeId, CancellationToken ct)
    {
        var category = await LoadOrThrowAsync(categoryId, ct);

        await _attributePolicy.EnsureExistsAsync(attributeId, ct);

        var candidate = new List<int>(category.AttributeIds) { attributeId };
        await _categoryPolicy.EnsureAttributesUniqueInTreeAsync(category, candidate, ct);

        category.AddAttribute(attributeId);

        var attribute = await _attributes.GetByIdAsync(attributeId, ct)
            ?? throw new DomainException($"Атрибут {attributeId} не найден", "Attribute.NotFound");

        await AddAttributeToSubtreeProductsAsync(categoryId, attributeId, attribute.ValueType, ct);
    }

    public async Task RemoveAttributeAsync(int categoryId, int attributeId, CancellationToken ct)
    {
        var category = await LoadOrThrowAsync(categoryId, ct);

        category.RemoveAttribute(attributeId);

        await RemoveAttributeFromSubtreeProductsAsync(categoryId, attributeId, ct);
    }

    public async Task SyncAttributesAsync(
        int categoryId,
        IReadOnlyList<int> attributeIds,
        CancellationToken ct)
    {
        if (attributeIds is null)
            throw new ArgumentNullException(nameof(attributeIds));

        var category = await LoadOrThrowAsync(categoryId, ct);

        if (attributeIds.Count > 0)
        {
            await _attributePolicy.EnsureAllExistAsync(attributeIds, ct);
            await _categoryPolicy.EnsureAttributesUniqueInTreeAsync(category, attributeIds, ct);
        }

        var current = category.AttributeIds.ToHashSet();
        var target = attributeIds.ToHashSet();

        var added = target.Except(current).ToList();
        var removed = current.Except(target).ToList();

        category.SyncAttributes(attributeIds);

        if (added.Count > 0)
        {
            var addedAttributes = await _attributes.GetByIdsAsync(added, ct);

            foreach (var attr in addedAttributes)
                await AddAttributeToSubtreeProductsAsync(categoryId, attr.Id, attr.ValueType, ct);
        }

        foreach (var attrId in removed)
            await RemoveAttributeFromSubtreeProductsAsync(categoryId, attrId, ct);
    }

    public async Task DeleteAsync(int categoryId, CancellationToken ct)
    {
        var category = await LoadOrThrowAsync(categoryId, ct);

        await _categoryPolicy.EnsureHasNoChildrenAsync(categoryId, ct);
        await _categoryPolicy.EnsureHasNoProductsAsync(categoryId, ct);

        _categories.Remove(category);
    }

    private async Task<Category> LoadOrThrowAsync(int categoryId, CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(categoryId, ct);
        if (category is null)
            throw new DomainException(
                $"Категория с id {categoryId} не найдена",
                "Category.NotFound");

        return category;
    }

    private async Task AddAttributeToSubtreeProductsAsync(
        int categoryId,
        int attributeId,
        AttributeValueType valueType,
        CancellationToken ct)
    {
        var categoryIds = await GetCategoryIdsWithDescendantsAsync(categoryId, ct);
        await _products.AddEmptyAttributeValueToSubtreeAsync(categoryIds, attributeId, valueType, ct);
    }

    private async Task RemoveAttributeFromSubtreeProductsAsync(
        int categoryId,
        int attributeId,
        CancellationToken ct)
    {
        var categoryIds = await GetCategoryIdsWithDescendantsAsync(categoryId, ct);
        await _products.RemoveAttributeValueFromSubtreeAsync(categoryIds, attributeId, ct);
    }

    private async Task<IReadOnlyList<int>> GetCategoryIdsWithDescendantsAsync(
        int categoryId,
        CancellationToken ct)
    {
        var descendants = await _categories.GetDescendantsAsync(categoryId, ct);

        var categoryIds = new List<int>(descendants.Count + 1) { categoryId };
        foreach (var descendant in descendants)
            categoryIds.Add(descendant.Id);

        return categoryIds;
    }
}