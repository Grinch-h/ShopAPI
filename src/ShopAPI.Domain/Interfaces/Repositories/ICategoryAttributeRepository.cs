using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface ICategoryAttributeRepository
{
    Task<CategoryAttribute?> GetByIdAsync(int id, CancellationToken ct);
    Task<IReadOnlyList<CategoryAttribute>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct);
    Task<bool> ExistsAsync(int id, CancellationToken ct);
    Task<bool> ExistsByNameAsync(string name, CancellationToken ct);
    Task<IReadOnlyList<CategoryAttribute>> GetAllAsync(CancellationToken ct);
    Task<PagedResult<CategoryAttribute>> GetPagedAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct);
    Task AddAsync(CategoryAttribute attribute, CancellationToken ct);
    void Remove(CategoryAttribute attribute);
}