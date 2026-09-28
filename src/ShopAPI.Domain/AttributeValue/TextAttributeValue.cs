using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.AttributeValue;

public class TextAttributeValue : AttributeBaseValue
{
    public StringValue? Value { get; private set; }

    public override bool HasValue => Value is not null;

    private TextAttributeValue() { }

    public TextAttributeValue(int attributeId, StringValue? value)
        : base(attributeId)
    {
        Value = value;
    }

    public override AttributeValueType ValueType => AttributeValueType.Text;
    public override object? GetRawValue() => Value?.Value;

    public override AttributeBaseValue UpdateValue(object? newValue)
    {
        if (newValue is null)
            return new TextAttributeValue(AttributeId, null);

        if (newValue is not string str)
            throw new DomainException("Новое значение должно быть строкой", "TextAttributeValue.InvalidType");

        return new TextAttributeValue(AttributeId, new StringValue(str));
    }

    public static TextAttributeValue Create(int attributeId, string? value)
        => value is not null
            ? new TextAttributeValue(attributeId, new StringValue(value))
            : new TextAttributeValue(attributeId, null);

    public override bool Equals(AttributeBaseValue? other)
        => other is TextAttributeValue t
           && AttributeId == t.AttributeId
           && (Value is null ? t.Value is null : Value.Equals(t.Value));
}