using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Interfaces.Services;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Domain.Tests.Fakes;

internal sealed class FakeTenantService : ITenantService
{
    public bool IsShowcase { get; set; }
    public bool IsQuantityTracked { get; set; } = true;

    public Task<int> GetCurrentTenantIdAsync(CancellationToken ct) => Task.FromResult(1);
    public Task<bool> IsShowcaseAsync(CancellationToken ct) => Task.FromResult(IsShowcase);
    public Task<bool> IsQuantityTrackedAsync(CancellationToken ct) => Task.FromResult(IsQuantityTracked);
}

internal sealed class FakeCategoryRepository : ICategoryRepository
{
    public Dictionary<int, Category> Categories { get; } = new();
    public HashSet<int> CategoriesWithChildren { get; } = new();
    public List<Category> Descendants { get; } = new();

    public Task<Category?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(Categories.TryGetValue(id, out var category) ? category : null);

    public Task<IReadOnlyList<Category>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(
            ids.Where(Categories.ContainsKey).Select(id => Categories[id]).ToList());

    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(Categories.Values.ToList());

    public Task<bool> ExistsAsync(int id, CancellationToken ct)
        => Task.FromResult(Categories.ContainsKey(id));

    public Task<bool> HasChildrenAsync(int id, CancellationToken ct)
        => Task.FromResult(CategoriesWithChildren.Contains(id));

    public Task<bool> HasAttributeAsync(int attributeId, CancellationToken ct)
        => Task.FromResult(false);

    public Task<IReadOnlyList<Category>> GetDescendantsAsync(int id, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Category>>(Descendants);

    public Task AddAsync(Category category, CancellationToken ct) => Task.CompletedTask;

    public void Remove(Category category) { }
}

internal sealed class FakeProductRepository : IProductRepository
{
    public HashSet<int> CategoryIdsWithProducts { get; } = new();
    public HashSet<int> AttributeIdsWithValues { get; } = new();
    public Product? ProductToReturn { get; set; }
    public Product? RemovedProduct { get; private set; }
    public bool SaveWasCalled { get; private set; }

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(ProductToReturn);

    public Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Product>>(
            ProductToReturn is not null && ids.Contains(ProductToReturn.Id)
                ? new[] { ProductToReturn }
                : Array.Empty<Product>());

    public Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct)
        => Task.FromResult(CategoryIdsWithProducts.Contains(categoryId));

    public Task<bool> HasAttributeValueAsync(int attributeId, CancellationToken ct)
        => Task.FromResult(AttributeIdsWithValues.Contains(attributeId));

    public Task<IReadOnlyList<Product>> GetByCategoryIdsAsync(IReadOnlyList<int> categoryIds, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Product>>(Array.Empty<Product>());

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
        => Task.FromResult(new PagedResult<Product>(Array.Empty<Product>(), 0));

    public Task AddAsync(Product product, CancellationToken ct) => Task.CompletedTask;

    public void Remove(Product product)
    {
        RemovedProduct = product;
    }

    public Task AddEmptyAttributeValueToSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        AttributeValueType valueType,
        CancellationToken ct) => Task.CompletedTask;

    public Task RemoveAttributeValueFromSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        CancellationToken ct) => Task.CompletedTask;
}
