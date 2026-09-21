using ShopAPI.Domain.Attributes;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface ICategoryAttributeRepository
{
    Task<CategoryAttribute?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CategoryAttribute>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task AddAsync(CategoryAttribute attribute, CancellationToken ct);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
}