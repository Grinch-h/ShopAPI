using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Attributes;

public class CategoryAttribute
{
    public int Id { get; private set; }
    public AttributeName Name { get; private set; }
    public AttributeValueType ValueType { get; private set; }
    public AttributeUnit? Unit { get; private set; }
    public bool IsActive { get; private set; } = true;

    public uint RowVersion { get; private set; } 

    private CategoryAttribute()
    {
        Name = null!;
        ValueType = null!;
    }

    internal CategoryAttribute(
        AttributeName name,
        AttributeValueType valueType,
        AttributeUnit? unit,
        bool isActive)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ValueType = valueType ?? throw new ArgumentNullException(nameof(valueType));

        if (valueType != AttributeValueType.Decimal && unit is not null)
            throw new DomainException(
                "Логические и текстовые атрибуты не могут иметь единицы измерения",
                "Attribute.IncompatibleUnit");

        Unit = unit;
        IsActive = isActive;
    }

    internal static CategoryAttribute Create(
        string name,
        string valueTypeCode,
        string? unit,
        bool isActive)
    {
        var attributeName = new AttributeName(name);
        var valueType = new AttributeValueType(valueTypeCode);
        var attributeUnit = unit is not null ? new AttributeUnit(unit) : null;

        return new CategoryAttribute(attributeName, valueType, attributeUnit, isActive);
    }

    // ===== Публичные методы =====

    public void Activate()
    {
        if (IsActive) return;
        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive) return;
        IsActive = false;
    }

    public void Toggle()
    {
        IsActive = !IsActive;
    }
}