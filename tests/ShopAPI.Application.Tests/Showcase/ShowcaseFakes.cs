using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Showcase.Filters;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Tests.Showcase;

// Фейк фильтрации по атрибутам: применяет условия в памяти по коллекции товаров
internal sealed class ShowcaseAttributeFilterRepository : IProductAttributeFilterRepository
{
    private readonly ShowcaseProductRepository _products;

    public ShowcaseAttributeFilterRepository(ShowcaseProductRepository products)
    {
        _products = products;
    }

    public Task<(IReadOnlyList<int> ProductIds, int TotalCount)> FilterProductIdsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<AttributeFilter> filters,
        AttributeSort? sort,
        int page,
        int pageSize,
        bool includeInactive,
        CancellationToken ct)
    {
        IEnumerable<Domain.Products.Product> query = _products.Products.Values
            .Where(p => categoryIds.Contains(p.CategoryId) && (includeInactive || p.IsActive));

        foreach (var filter in filters)
        {
            query = query.Where(p => p.AttributeValues.Any(v =>
                v.AttributeId == filter.AttributeId
                && filter.Kind switch
                {
                    AttributeFilterKind.Text => v.GetRawValue() as string == filter.TextValue,
                    AttributeFilterKind.Decimal => v.GetRawValue() is decimal d
                        && (filter.Min is null || d >= filter.Min)
                        && (filter.Max is null || d <= filter.Max),
                    AttributeFilterKind.Bool => v.GetRawValue() as bool? == filter.BoolValue,
                    _ => false,
                }));
        }

        if (sort is not null)
        {
            query = query.OrderBy(p => p.AttributeValues
                .Where(v => v.AttributeId == sort.AttributeId)
                .Select(v => v.GetRawValue() is decimal d ? d : decimal.MaxValue)
                .FirstOrDefault());
            if (sort.Descending)
                query = query.Reverse();
        }

        var all = query.ToList();
        var items = all.Skip((page - 1) * pageSize).Take(pageSize).Select(p => p.Id).ToList();

        return Task.FromResult<(IReadOnlyList<int>, int)>((items, all.Count));
    }

    public Task<IReadOnlyList<AttributeFilterDescriptor>> GetFilterDescriptorsAsync(
        IReadOnlyList<int> categoryIds,
        IReadOnlyList<int> attributeIds,
        bool includeInactive,
        CancellationToken ct)
        => Task.FromResult<IReadOnlyList<AttributeFilterDescriptor>>(
            Array.Empty<AttributeFilterDescriptor>());
}

// Фейки для сценариев витрины: категории с иерархией и товары с активностью
internal sealed class ShowcaseCategoryRepository : ICategoryRepository
{
    public Dictionary<int, Category> Categories { get; } = new();

    public Category Add(
        int id,
        string name,
        int? parentId,
        IEnumerable<int>? parentPath,
        bool isActive = true,
        IEnumerable<int>? attributeIds = null)
    {
        var category = Category.Create(
            name,
            null,
            isActive,
            parentId,
            parentPath ?? Array.Empty<int>(),
            attributeIds);

        typeof(Category).GetProperty(nameof(Category.Id))!
            .SetValue(category, id);

        Categories[id] = category;
        return category;
    }

    public Task<Category?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(Categories.TryGetValue(id, out var c) ? c : null);

    public Task<IReadOnlyList<Category>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(
            ids.Where(Categories.ContainsKey).Select(id => Categories[id]).ToList());

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(Categories.Values.OrderBy(c => c.Id).ToList());

    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Task.FromResult(Categories.ContainsKey(id));

    public Task<bool> HasChildrenAsync(int id, CancellationToken ct)
        => Task.FromResult(Categories.Values.Any(c => c.ParentCategoryId == id));

    public Task<bool> HasAttributeAsync(int attributeId, CancellationToken ct) => Task.FromResult(false);

    public Task<IReadOnlyList<Category>> GetDescendantsAsync(int id, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(
            Categories.Values.Where(c => c.ParentPath.Contains(id)).OrderBy(c => c.Id).ToList());

    public Task AddAsync(Category category, CancellationToken ct) => Task.CompletedTask;

    public void Remove(Category category) { }
}

internal sealed class ShowcaseProductRepository : IProductRepository
{
    public Dictionary<int, Product> Products { get; } = new();

    public Product Add(int id, string name, int categoryId, bool isActive, int? quantity = null, decimal? price = null)
    {
        var product = Product.Create(
            name,
            categoryId,
            price is null ? null : new Domain.Products.ValueObjects.Money(price.Value, "RUB"),
            quantity is null ? null : new Domain.Products.ValueObjects.Quantity(quantity.Value),
            null,
            null,
            null,
            isActive);

        typeof(Product).GetProperty(nameof(Product.Id))!
            .SetValue(product, id);

        Products[id] = product;
        return product;
    }

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(Products.TryGetValue(id, out var p) ? p : null);

    public Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Product>>(
            Products.Values.Where(p => ids.Contains(p.Id)).ToList());

    public Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct)
        => Task.FromResult(Products.Values.Any(p => p.CategoryId == categoryId));

    public Task<bool> HasAttributeValueAsync(int attributeId, CancellationToken ct) => Task.FromResult(false);

    public Task<IReadOnlyList<Product>> GetByCategoryIdsAsync(IReadOnlyList<int> categoryIds, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Product>>(
            Products.Values.Where(p => categoryIds.Contains(p.CategoryId)).ToList());

    public Task<PagedResult<Product>> GetPagedAsync(
        int? categoryId,
        string? search,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken ct)
        => Task.FromResult(new PagedResult<Product>(Array.Empty<Product>(), 0));

    public Task<PagedResult<Product>> GetPagedByCategoryIdsAsync(
        IReadOnlyList<int> categoryIds,
        bool? isActive,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = Products.Values.Where(p => categoryIds.Contains(p.CategoryId));

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        var all = query.OrderBy(p => p.Id).ToList();

        var items = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Task.FromResult(new PagedResult<Product>(items, all.Count));
    }

    public Task AddAsync(Product product, CancellationToken ct) => Task.CompletedTask;

    public void Remove(Product product) { }

    public Task AddEmptyAttributeValueToSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        Domain.Attributes.ValueObjects.AttributeValueType valueType,
        CancellationToken ct) => Task.CompletedTask;

    public Task RemoveAttributeValueFromSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        CancellationToken ct) => Task.CompletedTask;
}

internal sealed class ShowcaseImageUrlBuilder : IImageUrlBuilder
{
    public string BuildUrl(string key) => "http://cdn/" + key;
    public string ToKey(string url) => url;
}

internal sealed class ShowcaseTenantService : ITenantService
{
    public bool IsShowcase { get; set; }
    public bool IsQuantityTracked { get; set; } = true;

    public Task<int> GetCurrentTenantIdAsync(CancellationToken ct) => Task.FromResult(1);
    public Task<bool> IsShowcaseAsync(CancellationToken ct) => Task.FromResult(IsShowcase);
    public Task<bool> IsQuantityTrackedAsync(CancellationToken ct) => Task.FromResult(IsQuantityTracked);
}

internal sealed class ShowcaseAttributeRepository : ICategoryAttributeRepository
{
    public List<CategoryAttribute> Items { get; } = new();

    public CategoryAttribute Add(int id, string name, string valueType, string? unit = null, bool isActive = true)
    {
        var attribute = CategoryAttribute.Create(name, valueType, unit, isActive);
        typeof(CategoryAttribute).GetProperty(nameof(CategoryAttribute.Id))!.SetValue(attribute, id);
        Items.Add(attribute);
        return attribute;
    }

    public Task<CategoryAttribute?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(Items.FirstOrDefault(a => a.Id == id));

    public Task<IReadOnlyList<CategoryAttribute>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<CategoryAttribute>>(
            Items.Where(a => ids.Contains(a.Id)).ToList());

    public Task<IReadOnlyList<CategoryAttribute>> GetAllAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<CategoryAttribute>>(Items);

    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Task.FromResult(Items.Any(a => a.Id == id));

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
        => Task.FromResult(Items.Any(a => a.Name.Value == name));

    public Task<PagedResult<CategoryAttribute>> GetPagedAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
        => Task.FromResult(new PagedResult<CategoryAttribute>(Items, Items.Count));

    public Task AddAsync(CategoryAttribute attribute, CancellationToken ct)
    {
        Items.Add(attribute);
        return Task.CompletedTask;
    }

    public void Remove(CategoryAttribute attribute) => Items.Remove(attribute);
}
