using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared;
using ShopAPI.Domain.Users;

namespace ShopAPI.Application.Tests.Fakes;

internal sealed class FakeAdminUserRepository : IAdminUserRepository
{
    private readonly Dictionary<string, AdminUser> _users = new(StringComparer.OrdinalIgnoreCase);

    public void Add(AdminUser user)
    {
        _users[user.Login] = user;
    }

    public Task<AdminUser?> GetByLoginAsync(string login, CancellationToken ct)
        => Task.FromResult(_users.TryGetValue(AdminUser.NormalizeLogin(login), out var user) ? user : null);

    public Task<AdminUser?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(_users.Values.FirstOrDefault(u => u.Id == id));

    public Task<bool> AnyAsync(CancellationToken ct) => Task.FromResult(_users.Count > 0);

    public Task AddAsync(AdminUser user, CancellationToken ct)
    {
        Add(user);
        return Task.CompletedTask;
    }
}

internal sealed class FakePasswordHasher : IPasswordHasher
{
    public string Hash(string password) => "hash:" + password;

    public bool Verify(string password, string passwordHash) => passwordHash == "hash:" + password;
}

internal sealed class FakeProductRepository : IProductRepository
{
    public Product? ProductToReturn { get; set; }
    public Product? RemovedProduct { get; private set; }
    public int SaveCalls { get; private set; }

    public Task<Product?> GetByIdAsync(int id, CancellationToken ct) => Task.FromResult(ProductToReturn);

    public Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Product>>(
            ProductToReturn is not null && ids.Contains(ProductToReturn.Id)
                ? new[] { ProductToReturn }
                : Array.Empty<Product>());

    public Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct) => Task.FromResult(false);

    public Task<bool> HasAttributeValueAsync(int attributeId, CancellationToken ct) => Task.FromResult(false);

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
        Domain.Attributes.ValueObjects.AttributeValueType valueType,
        CancellationToken ct) => Task.CompletedTask;

    public Task RemoveAttributeValueFromSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        CancellationToken ct) => Task.CompletedTask;
}

internal sealed class FakeImageStorage : IImageStorage
{
    public List<string> DeletedKeys { get; } = new();
    public List<(string Action, string Key)> Events { get; } = new();

    public Task<string> UploadAsync(Stream stream, string contentType, string originalFileName, CancellationToken ct)
        => Task.FromResult("uploaded.png");

    public Task DeleteAsync(string key, CancellationToken ct)
    {
        DeletedKeys.Add(key);
        Events.Add(("delete", key));
        return Task.CompletedTask;
    }
}

internal sealed class FakeUnitOfWork : IUnitOfWork
{
    public int SaveCount { get; private set; }
    public object? LastEntity { get; private set; }
    public uint LastRowVersion { get; private set; }
    public List<string> Events { get; } = new();

    public Task<int> SaveChangesAsync(CancellationToken ct)
    {
        SaveCount++;
        Events.Add("save");
        return Task.FromResult(1);
    }

    public void SetOriginalRowVersion<TEntity>(TEntity entity, uint rowVersion) where TEntity : class
    {
        LastEntity = entity;
        LastRowVersion = rowVersion;
    }

    public async Task ExecuteInSerializableTransactionAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken ct)
    {
        await operation(ct);
    }

    public async Task<T> ExecuteInSerializableTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken ct)
    {
        return await operation(ct);
    }
}

internal sealed class FakeCategoryAttributeRepository : ICategoryAttributeRepository
{
    public List<CategoryAttribute> Items { get; } = new();

    public Task<CategoryAttribute?> GetByIdAsync(int id, CancellationToken ct)
        => Task.FromResult(Items.FirstOrDefault(a => a.Id == id));

    public Task<IReadOnlyList<CategoryAttribute>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
        => Task.FromResult<IReadOnlyList<CategoryAttribute>>(Items.Where(a => ids.Contains(a.Id)).ToList());

    public Task<bool> ExistsAsync(int id, CancellationToken ct) => Task.FromResult(Items.Any(a => a.Id == id));

    public Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
        => Task.FromResult(Items.Any(a => a.Name.Value == name));

    public Task<IReadOnlyList<CategoryAttribute>> GetAllAsync(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<CategoryAttribute>>(Items);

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
