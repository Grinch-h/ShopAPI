using Microsoft.EntityFrameworkCore;
using Npgsql;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared;
using ShopAPI.Infrastructure.Persistence;

namespace ShopAPI.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ShopDbContext _context;

    public ProductRepository(ShopDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.Products
            .Include(p => p.AdditionalImages)
            .Include(p => p.AttributeValues)
            .AsSplitQuery()
            .FirstOrDefaultAsync(p => p.Id == id, ct);
    }

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IReadOnlyList<int> ids, CancellationToken ct)
    {
        if (ids.Count == 0)
            return Array.Empty<Product>();

        return await _context.Products
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToListAsync(ct);
    }

    public async Task<bool> HasProductsInCategoryAsync(int categoryId, CancellationToken ct)
    {
        return await _context.Products
            .AnyAsync(p => p.CategoryId == categoryId, ct);
    }

    public async Task<bool> HasAttributeValueAsync(int attributeId, CancellationToken ct)
    {
        return await _context.Set<AttributeBaseValue>()
            .AnyAsync(v => v.AttributeId == attributeId, ct);
    }

    public async Task<IReadOnlyList<Product>> GetByCategoryIdsAsync(
        IReadOnlyList<int> categoryIds,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return Array.Empty<Product>();

        return await _context.Products
            .Include(p => p.AdditionalImages)
            .Include(p => p.AttributeValues)
            .Where(p => categoryIds.Contains(p.CategoryId))
            .ToListAsync(ct);
    }

    public async Task<PagedResult<Product>> GetPagedAsync(
        int? categoryId,
        string? search,
        bool? isActive,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.Products.AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(p => EF.Functions.ILike(p.Name.Value, pattern));
        }

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>(items, totalCount);
    }

    public async Task<PagedResult<Product>> GetPagedByCategoryIdsAsync(
        IReadOnlyList<int> categoryIds,
        bool? isActive,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return new PagedResult<Product>(Array.Empty<Product>(), 0);

        var query = _context.Products
            .AsNoTracking()
            .Where(p => categoryIds.Contains(p.CategoryId));

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(p => EF.Functions.ILike(p.Name.Value, pattern));
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderBy(p => p.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Product>(items, totalCount);
    }

    public async Task AddAsync(Product product, CancellationToken ct)
    {
        await _context.Products.AddAsync(product, ct);
    }

    public void Remove(Product product)
    {
        _context.Products.Remove(product);
    }

    public async Task AddEmptyAttributeValueToSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        AttributeValueType valueType,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return;

        const string sql = @"
            INSERT INTO attribute_values (product_id, attribute_id, value_kind)
            SELECT p.id, @attributeId, @valueKind
            FROM products p
            WHERE p.category_id = ANY(@categoryIds)
              AND NOT EXISTS (
                  SELECT 1 FROM attribute_values av
                  WHERE av.product_id = p.id AND av.attribute_id = @attributeId
              );";

        await _context.Database.ExecuteSqlRawAsync(
            sql,
            new[]
            {
                new NpgsqlParameter("attributeId", attributeId),
                new NpgsqlParameter("valueKind", valueType.Value),
                new NpgsqlParameter("categoryIds", categoryIds.ToArray()),
            },
            ct);
    }

    public async Task RemoveAttributeValueFromSubtreeAsync(
        IReadOnlyList<int> categoryIds,
        int attributeId,
        CancellationToken ct)
    {
        if (categoryIds.Count == 0)
            return;

        const string sql = @"
            DELETE FROM attribute_values
            WHERE attribute_id = @attributeId
              AND product_id IN (
                  SELECT id FROM products WHERE category_id = ANY(@categoryIds)
              );";

        await _context.Database.ExecuteSqlRawAsync(
            sql,
            new[]
            {
                new NpgsqlParameter("attributeId", attributeId),
                new NpgsqlParameter("categoryIds", categoryIds.ToArray()),
            },
            ct);
    }
}