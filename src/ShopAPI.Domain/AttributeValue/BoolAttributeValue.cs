using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.AttributeValue;

public class BoolAttributeValue : AttributeBaseValue
{
    public bool? Value { get; private set; }

    public override bool HasValue => Value.HasValue;

    private BoolAttributeValue() { }

    public BoolAttributeValue(int attributeId, bool? value)
        : base(attributeId)
    {
        Value = value;
    }

    public override AttributeValueType ValueType => AttributeValueType.Bool;
    public override object? GetRawValue() => Value;

    public override AttributeBaseValue UpdateValue(object? newValue)
    {
        if (newValue is null)
            return new BoolAttributeValue(AttributeId, null);

        if (newValue is not bool b)
            throw new DomainException("Новое значение должно быть булевым", "BoolAttributeValue.InvalidType");

        return new BoolAttributeValue(AttributeId, b);
    }

    public static BoolAttributeValue Create(int attributeId, bool? value)
        => new(attributeId, value);

    public override bool Equals(AttributeBaseValue? other)
        => other is BoolAttributeValue b
           && AttributeId == b.AttributeId
           && Value == b.Value;
}