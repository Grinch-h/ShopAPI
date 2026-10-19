using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.AttributeValue;

public class DecimalAttributeValue : AttributeBaseValue
{
    public DecimalValue? Value { get; private set; }

    public override bool HasValue => Value is not null;

    private DecimalAttributeValue() { }

    public DecimalAttributeValue(int attributeId, DecimalValue? value)
        : base(attributeId)
    {
        Value = value;
    }

    public override AttributeValueType ValueType => AttributeValueType.Decimal;
    public override object? GetRawValue() => Value?.Value;

    internal override void CopyValueFrom(AttributeBaseValue source)
    {
        if (source is not DecimalAttributeValue decimalValue)
            throw new DomainException(
                $"Нельзя скопировать значение типа {source.ValueType.Value} в числовое",
                "DecimalAttributeValue.TypeMismatch");

        Value = decimalValue.Value;
    }

    public static DecimalAttributeValue Create(int attributeId, decimal? value)
        => value.HasValue
            ? new DecimalAttributeValue(attributeId, new DecimalValue(value.Value))
            : new DecimalAttributeValue(attributeId, null);

    public override bool Equals(AttributeBaseValue? other)
        => other is DecimalAttributeValue d
           && AttributeId == d.AttributeId
           && (Value is null ? d.Value is null : Value.Equals(d.Value));
}