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

    internal override void CopyValueFrom(AttributeBaseValue source)
    {
        if (source is not BoolAttributeValue boolValue)
            throw new DomainException(
                $"Нельзя скопировать значение типа {source.ValueType.Value} в булево",
                "BoolAttributeValue.TypeMismatch");

        Value = boolValue.Value;
    }

    public static BoolAttributeValue Create(int attributeId, bool? value)
        => new(attributeId, value);

    public override bool Equals(AttributeBaseValue? other)
        => other is BoolAttributeValue b
           && AttributeId == b.AttributeId
           && Value == b.Value;
}