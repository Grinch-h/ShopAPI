using ShopAPI.Domain.Products;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct);
    Task<IReadOnlyList<Product>> GetByCategoryIdsAsync(IReadOnlyList<int> categoryIds, CancellationToken ct);
    Task AddAsync(Product product, CancellationToken ct);
}