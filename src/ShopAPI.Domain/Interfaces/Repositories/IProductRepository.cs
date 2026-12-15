using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct);
    Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct);
    Task<bool> HasAttributeValueAsync(int attributeId, CancellationToken ct);
    Task<IReadOnlyList<Product>> GetByCategoryIdsAsync(IReadOnlyList<int> categoryIds, CancellationToken ct);
    Task<PagedResult<Product>> GetPagedAsync(
        int? categoryId,
        string? search,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken ct);

    Task<PagedResult<Product>> GetPagedByCategoryIdsAsync(
        IReadOnlyList<int> categoryIds,
        bool? isActive,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct);

    Task AddAsync(Product product, CancellationToken ct);

    void Remove(Product product);

    Task AddEmptyAttributeValueToSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        AttributeValueType valueType,
        CancellationToken ct);

    Task RemoveAttributeValueFromSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        CancellationToken ct);
}