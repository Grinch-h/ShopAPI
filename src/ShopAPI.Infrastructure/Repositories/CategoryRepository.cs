using Microsoft.EntityFrameworkCore;
using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly ShopDbContext _context;

    public CategoryRepository(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.Categories
            .Include("_attributeLinks")
            .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<IReadOnlyList<Category>> GetByIdsAsync(
        IReadOnlyList<int> ids,
        CancellationToken ct)
    {
        if (ids.Count == 0)
            return Array.Empty<Category>();

        return await _context.Categories
            .Include("_attributeLinks")
            .Where(c => ids.Contains(c.Id))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct)
    {
        return await _context.Categories
            .Include("_attributeLinks")
            .OrderBy(c => c.Id)
            .ToListAsync(ct);
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == id, ct);
    }

    public async Task<bool> HasChildrenAsync(int id, CancellationToken ct)
    {
        return await _context.Categories
            .AnyAsync(c => c.ParentCategoryId == id, ct);
    }

    public async Task<bool> HasAttributeAsync(int attributeId, CancellationToken ct)
    {
        return await _context.Set<CategoryAttributeLink>()
            .AnyAsync(l => l.AttributeId == attributeId, ct);
    }

    public async Task<IReadOnlyList<Category>> GetDescendantsAsync(int id, CancellationToken ct)
    {
        return await _context.Categories
            .Include("_attributeLinks")
            .Where(c => EF.Property<List<int>>(c, "_parentPath").Contains(id))
            .ToListAsync(ct);
    }

    public async Task AddAsync(Category category, CancellationToken ct)
    {
        await _context.Categories.AddAsync(category, ct);
    }

    public void Remove(Category category)
    {
        _context.Categories.Remove(category);
    }
}