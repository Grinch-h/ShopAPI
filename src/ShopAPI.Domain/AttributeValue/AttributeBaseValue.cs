using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.AttributeValue;

public abstract class AttributeBaseValue : IEquatable<AttributeBaseValue>
{
    public int Id { get; private set; }
    public int AttributeId { get; private set; }
    public abstract AttributeValueType ValueType { get; }
    public abstract object? GetRawValue();
    public abstract bool HasValue { get; }

    protected AttributeBaseValue() { }

    protected AttributeBaseValue(int attributeId)
    {
        if (attributeId <= 0)
            throw new DomainException(
                "AttributeId должен быть положительным",
                "AttributeValue.InvalidAttributeId");

        AttributeId = attributeId;
    }

    /// <summary>
    /// Копирует значение из другого экземпляра того же типа, сохраняя Id текущего.
    /// Нужно для точечного обновления значений товара: если заменить экземпляр в коллекции,
    /// EF Core удалит строку и вставит новую с той же парой (ProductId, AttributeId),
    /// что может нарушить ux_attribute_values_product_attribute.
    /// </summary>
    internal abstract void CopyValueFrom(AttributeBaseValue source);

    public abstract bool Equals(AttributeBaseValue? other);

    public override bool Equals(object? obj) => Equals(obj as AttributeBaseValue);

    public override int GetHashCode() => HashCode.Combine(AttributeId, ValueType, GetRawValue());

    public static bool operator ==(AttributeBaseValue? left, AttributeBaseValue? right)
        => Equals(left, right);

    public static bool operator !=(AttributeBaseValue? left, AttributeBaseValue? right)
        => !Equals(left, right);
}