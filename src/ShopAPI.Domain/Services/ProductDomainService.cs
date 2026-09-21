using ShopAPI.Domain.Categories;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Policies;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Services;

public class ProductDomainService
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly TenantPolicy _tenantPolicy;
    private readonly CategoryPolicy _categoryPolicy;
    private readonly AttributePolicy _attributePolicy;
    private readonly AttributeValuePolicy _attributeValuePolicy;
    private readonly IUnitOfWork _uow;

    public ProductDomainService(
        IProductRepository products,
        ICategoryRepository categories,
        TenantPolicy tenantPolicy,
        CategoryPolicy categoryPolicy,
        AttributePolicy attributePolicy,
        AttributeValuePolicy attributeValuePolicy,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _tenantPolicy = tenantPolicy ?? throw new ArgumentNullException(nameof(tenantPolicy));
        _categoryPolicy = categoryPolicy ?? throw new ArgumentNullException(nameof(categoryPolicy));
        _attributePolicy = attributePolicy ?? throw new ArgumentNullException(nameof(attributePolicy));
        _attributeValuePolicy = attributeValuePolicy ?? throw new ArgumentNullException(nameof(attributeValuePolicy));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task<Product> CreateAsync(
        string name,
        int categoryId,
        Money? price,
        Quantity? quantity,
        string? mainImageUrl,
        IReadOnlyList<string>? additionalImageUrls,
        string? description,
        bool isActive,
        IReadOnlyList<AttributeValueSyncItem> attributeValues,
        CancellationToken ct)
    {
        if (attributeValues is null)
            attributeValues = Array.Empty<AttributeValueSyncItem>();

        await _tenantPolicy.EnsurePriceAllowedAsync(price, ct);
        await _tenantPolicy.EnsureQuantityAllowedAsync(quantity, ct);

        await _categoryPolicy.EnsureExistsAsync(categoryId, ct);
        await _categoryPolicy.EnsureIsLeafAsync(categoryId, ct);

        if (attributeValues.Count > 0)
        {
            _attributeValuePolicy.EnsureNoDuplicates(attributeValues);
            await _attributeValuePolicy.EnsureBelongToCategoryTreeAsync(categoryId, attributeValues, ct);
            await _attributeValuePolicy.EnsureAllTreeAttributesCoveredAsync(categoryId, attributeValues, ct);
            await _attributePolicy.EnsureAllActiveAsync(attributeValues.Select(x => x.AttributeId).ToList(), ct);
            await _attributePolicy.EnsureValueTypesMatchAsync(attributeValues, ct);
        }
        else
        {
            // Пустой список допустим только если у дерева нет атрибутов
            await _attributeValuePolicy.EnsureAllTreeAttributesCoveredAsync(categoryId, attributeValues, ct);
        }

        var product = Product.Create(
            name,
            categoryId,
            price,
            quantity,
            mainImageUrl,
            additionalImageUrls,
            description,
            isActive);

        if (attributeValues.Count > 0)
            product.SyncAttributeValues(attributeValues);

        await _products.AddAsync(product, ct);
        await _uow.SaveChangesAsync(ct);

        return product;
    }

    public async Task UpdateBasicInfoAsync(
        int productId,
        string name,
        string? mainImageUrl,
        string? description,
        bool isActive,
        CancellationToken ct)
    {
        var product = await LoadOrThrowAsync(productId, ct);

        product.Rename(new ProductName(name));

        if (mainImageUrl is null)
            product.RemoveMainImage();
        else
            product.SetMainImage(new Image(mainImageUrl));

        if (description is null)
            product.RemoveDescription();
        else
            product.SetDescription(new ProductDescription(description));

        if (isActive)
            product.Activate();
        else
            product.Deactivate();

        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetPriceAsync(int productId, Money? price, CancellationToken ct)
    {
        var product = await LoadOrThrowAsync(productId, ct);

        await _tenantPolicy.EnsurePriceAllowedAsync(price, ct);

        product.SetPrice(price);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task SetQuantityAsync(int productId, Quantity? quantity, CancellationToken ct)
    {
        var product = await LoadOrThrowAsync(productId, ct);

        await _tenantPolicy.EnsureQuantityAllowedAsync(quantity, ct);

        product.SetQuantity(quantity);
        await _uow.SaveChangesAsync(ct);
    }

    public async Task ReplaceAttributeValuesAsync(
        int productId,
        IReadOnlyList<AttributeValueSyncItem> attributeValues,
        CancellationToken ct)
    {
        if (attributeValues is null)
            throw new ArgumentNullException(nameof(attributeValues));

        var product = await LoadOrThrowAsync(productId, ct);

        _attributeValuePolicy.EnsureNoDuplicates(attributeValues);
        await _attributeValuePolicy.EnsureBelongToCategoryTreeAsync(product.CategoryId, attributeValues, ct);
        await _attributeValuePolicy.EnsureAllTreeAttributesCoveredAsync(product.CategoryId, attributeValues, ct);
        await _attributePolicy.EnsureAllActiveAsync(attributeValues.Select(x => x.AttributeId).ToList(), ct);
        await _attributePolicy.EnsureValueTypesMatchAsync(attributeValues, ct);

        product.SyncAttributeValues(attributeValues);
        await _uow.SaveChangesAsync(ct);
    }

    // ===== Приватные =====

    private async Task<Product> LoadOrThrowAsync(int productId, CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(productId, ct);
        if (product is null)
            throw new DomainException(
                $"Продукт с id {productId} не найден",
                "Product.NotFound");

        return product;
    }
}