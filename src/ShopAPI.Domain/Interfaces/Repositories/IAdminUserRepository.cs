using ShopAPI.Domain.Users;

namespace ShopAPI.Domain.Interfaces.Repositories;

public interface IAdminUserRepository
{
    Task<AdminUser?> GetByLoginAsync(string login, CancellationToken ct);
    Task<AdminUser?> GetByIdAsync(int id, CancellationToken ct);
    Task<bool> AnyAsync(CancellationToken ct);
    Task AddAsync(AdminUser user, CancellationToken ct);
}
