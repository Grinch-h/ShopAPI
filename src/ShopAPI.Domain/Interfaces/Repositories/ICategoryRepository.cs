using ShopAPI.Domain.Categories;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<Category>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct);
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<bool> HasChildrenAsync(int id, CancellationToken ct);
    Task<bool> HasAttributeAsync(int attributeId, CancellationToken ct);
    Task<IReadOnlyList<Category>> GetDescendantsAsync(int id, CancellationToken ct);
    Task AddAsync(Category category, CancellationToken ct);
    void Remove(Category category);
}