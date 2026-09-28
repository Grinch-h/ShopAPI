using Microsoft.EntityFrameworkCore;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Infrastructure.Persistence;
using Xunit;

namespace ShopAPI.Integration.Tests.Persistence;

public class QueryTranslationTests
{
    private static ShopDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseNpgsql("Host=localhost;Database=test;Username=test;Password=test")
            .Options;

        return new ShopDbContext(options);
    }

    [Fact]
    public void GetPagedWithoutSearch_Translates()
    {
        using var context = CreateContext();

        var query = context.CategoryAttributes
            .OrderBy(a => a.Name.Value)
            .Skip(0)
            .Take(10);

        var sql = query.ToQueryString();

        Assert.Contains("category_attributes", sql);
    }

    [Fact]
    public void GetPagedWithILike_Translates()
    {
        using var context = CreateContext();

        var pattern = "%test%";
        var query = context.CategoryAttributes
            .Where(a => EF.Functions.ILike(a.Name.Value, pattern))
            .OrderBy(a => a.Name.Value)
            .Skip(0)
            .Take(10);

        var sql = query.ToQueryString();

        Assert.Contains("ILIKE", sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ExistsByName_Translates()
    {
        using var context = CreateContext();
        var name = new AttributeName("test");

        var query = context.CategoryAttributes
            .Where(a => a.Name.Value == name.Value);

        var sql = query.ToQueryString();

        Assert.Contains("category_attributes", sql);
    }
    [Fact]
    public void GetDescendants_Translates()
    {
        using var context = CreateContext();

        var id = 5;
        var query = context.Categories
            .Where(c => EF.Property<List<int>>(c, "_parentPath").Contains(id));

        var sql = query.ToQueryString();

        Assert.Contains("parent_path", sql);
    }

    [Fact]
    public void ProductSearch_Translates()
    {
        using var context = CreateContext();

        var pattern = "%test%";
        var query = context.Products
            .Where(p => EF.Functions.ILike(p.Name.Value, pattern))
            .OrderBy(p => p.Name.Value);

        var sql = query.ToQueryString();

        Assert.Contains("ILIKE", sql, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ProductQuantityFilter_Translates()
    {
        using var context = CreateContext();

        var query = context.Products
            .Where(p => p.Quantity != null && p.Quantity.Value > 0);

        var sql = query.ToQueryString();

        Assert.Contains("quantity", sql);
    }
}