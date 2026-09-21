using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Products;

public class Product
{
    private const int MaxAdditionalImages = 10;

    public int Id { get; private set; }
    public ProductName Name { get; private set; }
    public Money? Price { get; private set; }
    public Image? MainImage { get; private set; }
    public Quantity? Quantity { get; private set; }
    public ProductDescription? Description { get; private set; }
    public bool IsActive { get; private set; } = true;
    public int CategoryId { get; private set; }

    private readonly List<ProductImage> _additionalImages = new();
    public IReadOnlyList<ProductImage> AdditionalImages => _additionalImages.AsReadOnly();

    private readonly List<AttributeBaseValue> _attributeValues = new();
    public IReadOnlyList<AttributeBaseValue> AttributeValues => _attributeValues.AsReadOnly();

    private Product()
    {
        Name = null!;
    }

    internal Product(
        ProductName name,
        int categoryId,
        Money? price,
        Quantity? quantity,
        Image? mainImage,
        ProductDescription? description,
        bool isActive)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));

        if (categoryId <= 0)
            throw new DomainException("CategoryId должен быть положительным", "Product.InvalidCategoryId");

        CategoryId = categoryId;
        Price = price;
        Quantity = quantity;
        MainImage = mainImage;
        Description = description;
        IsActive = isActive;
    }

    internal static Product Create(
        string name,
        int categoryId,
        Money? price,
        Quantity? quantity,
        string? mainImageUrl,
        IReadOnlyList<string>? additionalImageUrls,
        string? description,
        bool isActive)
    {
        if (categoryId <= 0)
            throw new DomainException("CategoryId должен быть положительным", "Product.InvalidCategoryId");

        var productName = new ProductName(name);
        var mainImage = mainImageUrl is not null ? new Image(mainImageUrl) : null;
        var desc = description is not null ? new ProductDescription(description) : null;

        var product = new Product(productName, categoryId, price, quantity, mainImage, desc, isActive);

        if (additionalImageUrls is not null)
        {
            if (additionalImageUrls.Count > MaxAdditionalImages)
                throw new DomainException(
                    $"Нельзя добавить больше {MaxAdditionalImages} дополнительных изображений",
                    "Product.TooManyImages");

            for (int i = 0; i < additionalImageUrls.Count; i++)
                product._additionalImages.Add(new ProductImage(new Image(additionalImageUrls[i]), i));
        }

        return product;
    }

    // ===== Публичные методы =====

    public void Rename(ProductName name)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public void SetMainImage(Image image)
    {
        MainImage = image ?? throw new ArgumentNullException(nameof(image));
    }

    public void RemoveMainImage() => MainImage = null;

    public void AddAdditionalImage(Image image)
    {
        if (image is null) throw new ArgumentNullException(nameof(image));

        if (_additionalImages.Count >= MaxAdditionalImages)
            throw new DomainException(
                $"Нельзя добавить больше {MaxAdditionalImages} дополнительных изображений",
                "Product.TooManyImages");

        _additionalImages.Add(new ProductImage(image, _additionalImages.Count));
    }

    public void RemoveAdditionalImage(int imageId)
    {
        var image = _additionalImages.FirstOrDefault(i => i.Id == imageId)
            ?? throw new DomainException("Изображение не найдено", "Product.ImageNotFound");

        _additionalImages.Remove(image);
        ReindexAdditionalImages();
    }

    public void ReorderAdditionalImages(IReadOnlyList<int> orderedIds)
    {
        if (orderedIds is null) throw new ArgumentNullException(nameof(orderedIds));

        if (orderedIds.Count != _additionalImages.Count)
            throw new DomainException(
                "Количество id не совпадает с количеством изображений",
                "Product.InvalidImageOrderCount");

        if (orderedIds.Distinct().Count() != orderedIds.Count)
            throw new DomainException(
                "Список id содержит дубликаты",
                "Product.DuplicateImageOrderIds");

        var map = _additionalImages.ToDictionary(i => i.Id);

        if (orderedIds.Any(id => !map.ContainsKey(id)))
            throw new DomainException(
                "Список содержит неизвестный id изображения",
                "Product.UnknownImageId");

        _additionalImages.Clear();
        foreach (var id in orderedIds)
            _additionalImages.Add(map[id]);

        ReindexAdditionalImages();
    }

    public void SetDescription(ProductDescription description)
    {
        Description = description ?? throw new ArgumentNullException(nameof(description));
    }

    public void RemoveDescription() => Description = null;

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
    public void Toggle() => IsActive = !IsActive;

    public void IncreaseQuantity(int amount)
    {
        if (Quantity is null)
            throw new DomainException("Количество не задано", "Product.QuantityNotSet");

        if (amount <= 0)
            throw new DomainException(
                "Увеличить количество можно только на положительное число",
                "Quantity.InvalidIncrease");

        Quantity = new Quantity(Quantity.Value + amount);
    }

    public void DecreaseQuantity(int amount)
    {
        if (Quantity is null)
            throw new DomainException("Количество не задано", "Product.QuantityNotSet");

        if (amount <= 0)
            throw new DomainException(
                "Уменьшить количество можно только на положительное число",
                "Quantity.InvalidDecrease");

        if (Quantity.Value < amount)
            throw new DomainException("Недостаточно товара на складе", "Quantity.Insufficient");

        Quantity = new Quantity(Quantity.Value - amount);
    }

    // ===== Внутренние методы =====

    internal void SetPrice(Money? price) => Price = price;

    internal void SetQuantity(Quantity? quantity) => Quantity = quantity;

    internal void SyncAttributeValues(IReadOnlyList<AttributeValueSyncItem> newItems)
    {
        if (newItems is null) throw new ArgumentNullException(nameof(newItems));

        if (newItems.Select(x => x.AttributeId).Distinct().Count() != newItems.Count)
            throw new DomainException(
                "Список содержит дубликаты AttributeId",
                "Product.DuplicateAttributeValueSync");

        var existingById = _attributeValues.ToDictionary(v => v.AttributeId);
        var result = new List<AttributeBaseValue>(newItems.Count);

        foreach (var item in newItems)
        {
            if (existingById.TryGetValue(item.AttributeId, out var existing)
                && existing.ValueType != item.ValueType)
            {
                throw new DomainException(
                    "Нельзя изменить тип значения атрибута",
                    "Product.AttributeValueTypeChange");
            }

            var value = AttributeValueFactory.Create(item.AttributeId, item.ValueType, item.Value);
            result.Add(value);
        }


        _attributeValues.Clear();
        _attributeValues.AddRange(result);
    }


    internal void EnsureAttributeValueExists(int attributeId, AttributeValueType valueType)
    {
        if (_attributeValues.Any(v => v.AttributeId == attributeId))
            return;

        var value = AttributeValueFactory.Create(attributeId, valueType, null);
        _attributeValues.Add(value);
    }

    internal void RemoveAttributeValueIfExists(int attributeId)
    {
        _attributeValues.RemoveAll(v => v.AttributeId == attributeId);
    }

    // ===== Приватные =====

    private void ReindexAdditionalImages()
    {
        for (int i = 0; i < _additionalImages.Count; i++)
            _additionalImages[i].SetOrder(i);
    }
}