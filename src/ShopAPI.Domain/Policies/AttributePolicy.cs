using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Policies;

public class AttributePolicy
{
    private readonly ICategoryAttributeRepository _attributes;
    private readonly ICategoryRepository _categories;
    private readonly IProductRepository _products;

    public AttributePolicy(
        ICategoryAttributeRepository attributes,
        ICategoryRepository categories,
        IProductRepository products)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _products = products ?? throw new ArgumentNullException(nameof(products));
    }

    public async Task EnsureExistsAsync(int attributeId, CancellationToken ct)
    {
        if (attributeId <= 0)
            throw new DomainException("AttributeId должен быть положительным", "Attribute.InvalidId");

        if (!await _attributes.ExistsAsync(attributeId, ct))
            throw new DomainException(
                $"Атрибут с id {attributeId} не найден",
                "Attribute.NotFound");
    }

    public async Task EnsureAllExistAsync(IReadOnlyList<int> attributeIds, CancellationToken ct)
    {
        if (attributeIds is null) throw new ArgumentNullException(nameof(attributeIds));
        if (attributeIds.Count == 0) return;

        var loaded = await _attributes.GetByIdsAsync(attributeIds, ct);
        var found = loaded.Select(a => a.Id).ToHashSet();

        var missing = attributeIds.Where(id => !found.Contains(id)).ToList();
        if (missing.Count > 0)
            throw new DomainException(
                $"Атрибуты не найдены: {string.Join(", ", missing)}",
                "Attribute.SomeNotFound");
    }

    public async Task EnsureNameUniqueAsync(string name, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Имя атрибута не может быть пустым", "AttributeName.Empty");

        if (await _attributes.ExistsByNameAsync(name.Trim(), ct))
            throw new DomainException(
                $"Атрибут с именем '{name}' уже существует",
                "Attribute.NameNotUnique");
    }

    public async Task EnsureNotUsedAsync(int attributeId, CancellationToken ct)
    {
        if (await _categories.HasAttributeAsync(attributeId, ct))
            throw new DomainException(
                $"Атрибут {attributeId} используется в категориях и не может быть удалён",
                "Attribute.UsedInCategories");

        if (await _products.HasAttributeValueAsync(attributeId, ct))
            throw new DomainException(
                $"Атрибут {attributeId} имеет значения у товаров и не может быть удалён",
                "Attribute.HasProductValues");
    }

    public async Task EnsureValueTypesMatchAsync(
        IReadOnlyList<AttributeValueSyncItem> items,
        CancellationToken ct)
    {
        if (items is null) throw new ArgumentNullException(nameof(items));
        if (items.Count == 0) return;

        var ids = items.Select(x => x.AttributeId).ToList();
        var loaded = await _attributes.GetByIdsAsync(ids, ct);
        var map = loaded.ToDictionary(a => a.Id);

        foreach (var item in items)
        {
            if (!map.TryGetValue(item.AttributeId, out var attribute))
                throw new DomainException(
                    $"Атрибут с id {item.AttributeId} не найден",
                    "Attribute.NotFound");

            if (attribute.ValueType != item.ValueType)
                throw new DomainException(
                    $"Тип значения для атрибута {item.AttributeId} не совпадает с типом атрибута",
                    "Attribute.ValueTypeMismatch");
        }
    }
}