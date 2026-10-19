using Microsoft.EntityFrameworkCore;
using ShopAPI.Domain.Attributes;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

public class CategoryAttributeRepository : ICategoryAttributeRepository
{
    private readonly ShopDbContext _context;

    public CategoryAttributeRepository(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<CategoryAttribute?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.CategoryAttributes
            .FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<IReadOnlyList<CategoryAttribute>> GetByIdsAsync(
        IReadOnlyList<int> ids,
        CancellationToken ct)
    {
        if (ids.Count == 0)
            return Array.Empty<CategoryAttribute>();

        return await _context.CategoryAttributes
            .Where(a => ids.Contains(a.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct)
    {
        return await _context.CategoryAttributes
            .AnyAsync(a => a.Id == id, ct);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct)
    {
        var attributeName = new AttributeName(name);

        return await _context.CategoryAttributes
            .AnyAsync(a => a.Name.Value == attributeName.Value, ct);
    }

    public async Task<IReadOnlyList<CategoryAttribute>> GetAllAsync(CancellationToken ct)
    {
        return await _context.CategoryAttributes
            .OrderBy(a => a.Name.Value)
            .ToListAsync(ct);
    }

    public async Task<PagedResult<CategoryAttribute>> GetPagedAsync(
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.CategoryAttributes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(a => EF.Functions.ILike(a.Name.Value, pattern));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(a => a.Name.Value)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<CategoryAttribute>(items, totalCount);
    }

    public async Task AddAsync(CategoryAttribute attribute, CancellationToken ct)
    {
        await _context.CategoryAttributes.AddAsync(attribute, ct);
    }

    public void Remove(CategoryAttribute attribute)
    {
        _context.CategoryAttributes.Remove(attribute);
    }
}