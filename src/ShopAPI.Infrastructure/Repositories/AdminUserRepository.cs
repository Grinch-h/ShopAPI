using Microsoft.EntityFrameworkCore;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Users;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

public class AdminUserRepository : IAdminUserRepository
{
    private readonly ShopDbContext _context;

    public AdminUserRepository(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<AdminUser?> GetByLoginAsync(string login, CancellationToken ct)
    {
        var normalized = AdminUser.NormalizeLogin(login);
        return await _context.AdminUsers.FirstOrDefaultAsync(u => u.Login == normalized, ct);
    }

    public async Task<AdminUser?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.AdminUsers.FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<bool> AnyAsync(CancellationToken ct)
    {
        return await _context.AdminUsers.AnyAsync(ct);
    }

    public async Task AddAsync(AdminUser user, CancellationToken ct)
    {
        await _context.AdminUsers.AddAsync(user, ct);
    }
}
