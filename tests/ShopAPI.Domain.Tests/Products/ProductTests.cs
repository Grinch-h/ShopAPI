using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using Xunit;

namespace ShopAPI.Domain.Tests.Products;

public class ProductTests
{
    private static Product NewProduct(
        Money? price = null,
        Quantity? quantity = null,
        string? mainImage = null,
        IReadOnlyList<string>? additional = null,
        string name = "Товар")
        => Product.Create(name, 1, price, quantity, mainImage, additional, null, true);

    [Fact]
    public void Create_SetsDefaults()
    {
        var product = NewProduct();

        Assert.Equal("Товар", product.Name.Value);
        Assert.Equal(1, product.CategoryId);
        Assert.True(product.IsActive);
        Assert.Empty(product.AdditionalImages);
    }

    [Fact]
    public void Create_TrimsName()
    {
        Assert.Equal("iPhone", NewProduct(name: "  iPhone  ").Name.Value);
    }

    [Fact]
    public void Create_WithNonPositiveCategory_Throws()
    {
        var ex = Assert.Throws<DomainException>(
            () => Product.Create("Товар", 0, null, null, null, null, null, true));

        Assert.Equal("Product.InvalidCategoryId", ex.ErrorCode);
    }

    [Fact]
    public void Create_WithMoreThanTenAdditionalImages_Throws()
    {
        var images = Enumerable.Range(0, 11).Select(i => $"{i}.png").ToList();

        var ex = Assert.Throws<DomainException>(() => NewProduct(additional: images));

        Assert.Equal("Product.TooManyImages", ex.ErrorCode);
    }

    [Fact]
    public void Create_AdditionalImages_GetSequentialOrder()
    {
        var product = NewProduct(additional: new[] { "a.png", "b.png", "c.png" });

        Assert.Equal(new[] { 0, 1, 2 }, product.AdditionalImages.Select(i => i.Order));
    }

    [Fact]
    public void AddAdditionalImage_IncrementsOrder()
    {
        var product = NewProduct(additional: new[] { "a.png" });

        product.AddAdditionalImage(new ShopAPI.Domain.Shared.ValueObjects.Image("b.png"));

        Assert.Equal(2, product.AdditionalImages.Count);
        Assert.Equal(1, product.AdditionalImages[^1].Order);
    }

    [Fact]
    public void AddAdditionalImage_OverLimit_Throws()
    {
        var images = Enumerable.Range(0, 10).Select(i => $"{i}.png").ToList();
        var product = NewProduct(additional: images);

        var ex = Assert.Throws<DomainException>(
            () => product.AddAdditionalImage(new ShopAPI.Domain.Shared.ValueObjects.Image("extra.png")));

        Assert.Equal("Product.TooManyImages", ex.ErrorCode);
    }

    [Fact]
    public void RemoveAdditionalImage_UnknownId_Throws()
    {
        var product = NewProduct(additional: new[] { "a.png" });

        var ex = Assert.Throws<DomainException>(() => product.RemoveAdditionalImage(123));

        Assert.Equal("Product.ImageNotFound", ex.ErrorCode);
    }

    [Fact]
    public void ReorderAdditionalImages_InvalidCount_Throws()
    {
        var product = NewProduct(additional: new[] { "a.png", "b.png" });

        var ex = Assert.Throws<DomainException>(() => product.ReorderAdditionalImages(new[] { 0 }));

        Assert.Equal("Product.InvalidImageOrderCount", ex.ErrorCode);
    }

    [Fact]
    public void ReorderAdditionalImages_Duplicates_Throws()
    {
        var product = NewProduct(additional: new[] { "a.png", "b.png" });

        var ex = Assert.Throws<DomainException>(() => product.ReorderAdditionalImages(new[] { 0, 0 }));

        Assert.Equal("Product.DuplicateImageOrderIds", ex.ErrorCode);
    }

    [Fact]
    public void ReorderAdditionalImages_UnknownId_Throws()
    {
        var product = NewProduct(additional: new[] { "a.png" });

        var ex = Assert.Throws<DomainException>(() => product.ReorderAdditionalImages(new[] { 99 }));

        Assert.Equal("Product.UnknownImageId", ex.ErrorCode);
    }

    [Fact]
    public void IncreaseQuantity_AddsAmount()
    {
        var product = NewProduct(quantity: new Quantity(5));

        product.IncreaseQuantity(3);

        Assert.Equal(8, product.Quantity!.Value);
    }

    [Fact]
    public void IncreaseQuantity_NonPositiveAmount_Throws()
    {
        var product = NewProduct(quantity: new Quantity(5));

        var ex = Assert.Throws<DomainException>(() => product.IncreaseQuantity(0));

        Assert.Equal("Quantity.InvalidIncrease", ex.ErrorCode);
    }

    [Fact]
    public void IncreaseQuantity_Overflow_Throws()
    {
        var product = NewProduct(quantity: new Quantity(int.MaxValue));

        var ex = Assert.Throws<DomainException>(() => product.IncreaseQuantity(1));

        Assert.Equal("Quantity.Overflow", ex.ErrorCode);
    }

    [Fact]
    public void IncreaseQuantity_WhenQuantityNotSet_Throws()
    {
        var product = NewProduct();

        var ex = Assert.Throws<DomainException>(() => product.IncreaseQuantity(1));

        Assert.Equal("Product.QuantityNotSet", ex.ErrorCode);
    }

    [Fact]
    public void DecreaseQuantity_SubtractsAmount()
    {
        var product = NewProduct(quantity: new Quantity(5));

        product.DecreaseQuantity(3);

        Assert.Equal(2, product.Quantity!.Value);
    }

    [Fact]
    public void DecreaseQuantity_Insufficient_Throws()
    {
        var product = NewProduct(quantity: new Quantity(5));

        var ex = Assert.Throws<DomainException>(() => product.DecreaseQuantity(10));

        Assert.Equal("Quantity.Insufficient", ex.ErrorCode);
    }

    [Fact]
    public void DecreaseQuantity_NonPositiveAmount_Throws()
    {
        var product = NewProduct(quantity: new Quantity(5));

        var ex = Assert.Throws<DomainException>(() => product.DecreaseQuantity(0));

        Assert.Equal("Quantity.InvalidDecrease", ex.ErrorCode);
    }

    [Fact]
    public void ActivateDeactivateToggle_ChangeIsActive()
    {
        var product = NewProduct();

        product.Deactivate();
        Assert.False(product.IsActive);

        product.Toggle();
        Assert.True(product.IsActive);

        product.Deactivate();
        product.Activate();
        Assert.True(product.IsActive);
    }

    [Fact]
    public void SyncAttributeValues_AddsValuesOfAllTypes()
    {
        var product = NewProduct();

        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "Чёрный"),
            new AttributeValueSyncItem(2, AttributeValueType.Decimal, 1.5m),
            new AttributeValueSyncItem(3, AttributeValueType.Bool, true),
        });

        Assert.Equal(3, product.AttributeValues.Count);
        Assert.IsType<TextAttributeValue>(product.AttributeValues[0]);
        Assert.IsType<DecimalAttributeValue>(product.AttributeValues[1]);
        Assert.IsType<BoolAttributeValue>(product.AttributeValues[2]);
        Assert.Equal("Чёрный", product.AttributeValues[0].GetRawValue());
        Assert.Equal(1.5m, product.AttributeValues[1].GetRawValue());
        Assert.Equal(true, product.AttributeValues[2].GetRawValue());
    }

    [Fact]
    public void SyncAttributeValues_UpdatesExistingInPlace_AddsAndRemoves()
    {
        var product = NewProduct();
        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "старое"),
            new AttributeValueSyncItem(2, AttributeValueType.Decimal, 10m),
        });

        var existing = product.AttributeValues.Single(v => v.AttributeId == 1);

        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "новое"),
            new AttributeValueSyncItem(3, AttributeValueType.Bool, true),
        });

        Assert.Equal(2, product.AttributeValues.Count);
        Assert.Same(existing, product.AttributeValues.Single(v => v.AttributeId == 1));
        Assert.Equal("новое", existing.GetRawValue());
        Assert.DoesNotContain(product.AttributeValues, v => v.AttributeId == 2);
        Assert.Contains(product.AttributeValues, v => v.AttributeId == 3);
    }

    [Fact]
    public void SyncAttributeValues_DuplicateAttributeId_Throws()
    {
        var product = NewProduct();

        var ex = Assert.Throws<DomainException>(() => product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "a"),
            new AttributeValueSyncItem(1, AttributeValueType.Text, "b"),
        }));

        Assert.Equal("Product.DuplicateAttributeValueSync", ex.ErrorCode);
    }

    [Fact]
    public void SyncAttributeValues_TypeChange_ThrowsAndKeepsState()
    {
        var product = NewProduct();
        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "a"),
        });

        var ex = Assert.Throws<DomainException>(() => product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Decimal, 1m),
        }));

        Assert.Equal("Product.AttributeValueTypeChange", ex.ErrorCode);
        Assert.Equal("a", product.AttributeValues.Single().GetRawValue());
    }

    [Fact]
    public void SyncAttributeValues_InvalidValue_ThrowsAndKeepsState()
    {
        var product = NewProduct();
        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "a"),
        });

        var ex = Assert.Throws<DomainException>(() => product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "b"),
            new AttributeValueSyncItem(2, AttributeValueType.Decimal, "not-a-number"),
        }));

        Assert.Equal("AttributeValue.InvalidDecimal", ex.ErrorCode);
        Assert.Equal("a", product.AttributeValues.Single().GetRawValue());
    }

    [Fact]
    public void SyncAttributeValues_EmptyList_RemovesAllValues()
    {
        var product = NewProduct();
        product.SyncAttributeValues(new[]
        {
            new AttributeValueSyncItem(1, AttributeValueType.Text, "a"),
        });

        product.SyncAttributeValues(Array.Empty<AttributeValueSyncItem>());

        Assert.Empty(product.AttributeValues);
    }
}
