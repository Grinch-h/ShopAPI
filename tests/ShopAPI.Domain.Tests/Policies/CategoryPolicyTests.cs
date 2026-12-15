using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Policies;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Tests.Fakes;
using Xunit;

namespace ShopAPI.Domain.Tests.Policies;

public class CategoryPolicyTests
{
    private static Category CategoryWithPath(params int[] parentPath)
        => Category.Create("Категория", null, true, null, parentPath, null);

    [Fact]
    public async Task DepthAllowed_ParentAtDepthNine_IsAllowed()
    {
        var categories = new FakeCategoryRepository();
        categories.Categories[5] = CategoryWithPath(1, 2, 3, 4, 5, 6, 7, 8);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        await policy.EnsureDepthAllowedAsync(5, CancellationToken.None);
    }

    [Fact]
    public async Task DepthAllowed_ParentAtDepthTen_Throws()
    {
        var categories = new FakeCategoryRepository();
        categories.Categories[5] = CategoryWithPath(1, 2, 3, 4, 5, 6, 7, 8, 9);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureDepthAllowedAsync(5, CancellationToken.None));

        Assert.Equal("Category.MaxDepthExceeded", ex.ErrorCode);
    }

    [Fact]
    public async Task ParentWithProducts_Throws()
    {
        var products = new FakeProductRepository();
        products.CategoryIdsWithProducts.Add(5);
        var policy = new CategoryPolicy(new FakeCategoryRepository(), products);

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureParentHasNoProductsAsync(5, CancellationToken.None));

        Assert.Equal("Category.ParentHasProducts", ex.ErrorCode);
    }

    [Fact]
    public async Task Empty_WithChildren_Throws()
    {
        var categories = new FakeCategoryRepository();
        categories.CategoriesWithChildren.Add(5);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureCategoryIsEmptyAsync(5, CancellationToken.None));

        Assert.Equal("Category.HasChildren", ex.ErrorCode);
    }

    [Fact]
    public async Task Empty_WithProducts_Throws()
    {
        var products = new FakeProductRepository();
        products.CategoryIdsWithProducts.Add(5);
        var policy = new CategoryPolicy(new FakeCategoryRepository(), products);

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureCategoryIsEmptyAsync(5, CancellationToken.None));

        Assert.Equal("Category.HasProducts", ex.ErrorCode);
    }

    [Fact]
    public async Task IsLeaf_WithChildren_Throws()
    {
        var categories = new FakeCategoryRepository();
        categories.Categories[5] = CategoryWithPath();
        categories.CategoriesWithChildren.Add(5);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureIsLeafAsync(5, CancellationToken.None));

        Assert.Equal("Category.NotLeaf", ex.ErrorCode);
    }

    [Fact]
    public async Task AttributesUnique_AncestorConflict_Throws()
    {
        var categories = new FakeCategoryRepository();
        categories.Categories[1] = Category.Create(
            "Родитель", null, true, null, null, new[] { 5 });
        var category = Category.Create(
            "Потомок", null, true, 1, new[] { 1 }, null);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureAttributesUniqueInTreeAsync(category, new[] { 5 }, CancellationToken.None));

        Assert.Equal("Category.AttributeDuplicateInTree", ex.ErrorCode);
    }

    [Fact]
    public async Task AttributesUnique_NoConflict_IsAllowed()
    {
        var categories = new FakeCategoryRepository();
        categories.Categories[1] = Category.Create(
            "Родитель", null, true, null, null, new[] { 5 });
        var category = Category.Create(
            "Потомок", null, true, 1, new[] { 1 }, null);
        var policy = new CategoryPolicy(categories, new FakeProductRepository());

        await policy.EnsureAttributesUniqueInTreeAsync(category, new[] { 6 }, CancellationToken.None);
    }

    [Fact]
    public async Task Exists_InvalidId_Throws()
    {
        var policy = new CategoryPolicy(new FakeCategoryRepository(), new FakeProductRepository());

        var ex = await Assert.ThrowsAsync<DomainException>(
            () => policy.EnsureExistsAsync(0, CancellationToken.None));

        Assert.Equal("Category.InvalidId", ex.ErrorCode);
    }
}
