using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Categories.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Domain.Tests.Categories;

public class CategoryTests
{
    private static Category NewCategory(
        int? parentCategoryId = null,
        IEnumerable<int>? parentPath = null,
        IEnumerable<int>? attributeIds = null)
        => Category.Create("Категория", null, true, parentCategoryId, parentPath, attributeIds);

    [Fact]
    public void Create_SetsParentPathAndOwnAttributes()
    {
        var category = NewCategory(parentCategoryId: 2, parentPath: new[] { 1, 2 }, attributeIds: new[] { 10, 20 });

        Assert.Equal(2, category.ParentCategoryId);
        Assert.Equal(new[] { 1, 2 }, category.ParentPath);
        Assert.Equal(new[] { 10, 20 }, category.AttributeIds);
    }

    [Fact]
    public void Rename_ChangesName()
    {
        var category = NewCategory();

        category.Rename(new CategoryName("  Новое  "));

        Assert.Equal("Новое", category.Name.Value);
    }

    [Fact]
    public void AddAttribute_AddsAndRejectsDuplicates()
    {
        var category = NewCategory();

        category.AddAttribute(5);
        Assert.Equal(new[] { 5 }, category.AttributeIds);

        var duplicate = Assert.Throws<DomainException>(() => category.AddAttribute(5));
        Assert.Equal("Category.AttributeAlreadyExists", duplicate.ErrorCode);

        var invalid = Assert.Throws<DomainException>(() => category.AddAttribute(0));
        Assert.Equal("Category.InvalidAttributeId", invalid.ErrorCode);
    }

    [Fact]
    public void RemoveAttribute_RemovesAndThrowsWhenMissing()
    {
        var category = NewCategory(attributeIds: new[] { 5 });

        category.RemoveAttribute(5);
        Assert.Empty(category.AttributeIds);

        var ex = Assert.Throws<DomainException>(() => category.RemoveAttribute(5));
        Assert.Equal("Category.AttributeNotFound", ex.ErrorCode);
    }

    [Fact]
    public void SyncAttributes_ReplacesAndValidates()
    {
        var category = NewCategory(attributeIds: new[] { 1, 2 });

        category.SyncAttributes(new[] { 3 });
        Assert.Equal(new[] { 3 }, category.AttributeIds);

        var invalidId = Assert.Throws<DomainException>(() => category.SyncAttributes(new[] { 0 }));
        Assert.Equal("Category.InvalidAttributeId", invalidId.ErrorCode);

        var duplicate = Assert.Throws<DomainException>(() => category.SyncAttributes(new[] { 3, 3 }));
        Assert.Equal("Category.DuplicateAttributeSync", duplicate.ErrorCode);
    }

    [Fact]
    public void ActivateDeactivateToggle_ChangeIsActive()
    {
        var category = NewCategory();

        category.Deactivate();
        Assert.False(category.IsActive);

        category.Toggle();
        Assert.True(category.IsActive);

        category.Deactivate();
        category.Activate();
        Assert.True(category.IsActive);
    }
}
