using System.Globalization;
using ShopAPI.Domain.Attributes.ValueObjects;
using ShopAPI.Domain.AttributeValue.ValueObjects;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.AttributeValue;

public static class AttributeValueFactory
{
    public static AttributeBaseValue Create(int attributeId, AttributeValueType valueType, object? value)
    {
        if (valueType == AttributeValueType.Text)
            return CreateText(attributeId, value);

        if (valueType == AttributeValueType.Decimal)
            return CreateDecimal(attributeId, value);

        if (valueType == AttributeValueType.Bool)
            return CreateBool(attributeId, value);

        throw new DomainException("Неизвестный тип атрибута", "AttributeValue.UnknownType");
    }

    private static TextAttributeValue CreateText(int attributeId, object? value)
    {
        if (value is null)
            return new TextAttributeValue(attributeId, null);

        if (value is string str)
            return new TextAttributeValue(attributeId, new StringValue(str));

        throw new DomainException(
            "Значение текстового атрибута должно быть строкой",
            "AttributeValue.InvalidStringType");
    }

    private static DecimalAttributeValue CreateDecimal(int attributeId, object? value)
    {
        if (value is null)
            return new DecimalAttributeValue(attributeId, null);

        if (value is decimal dec)
            return new DecimalAttributeValue(attributeId, new DecimalValue(dec));

        if (value is int i)
            return new DecimalAttributeValue(attributeId, new DecimalValue(i));

        if (value is long l)
            return new DecimalAttributeValue(attributeId, new DecimalValue(l));

        if (value is string s)
        {
            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
                throw new DomainException(
                    $"Некорректное числовое значение: '{s}'",
                    "AttributeValue.InvalidDecimal");

            return new DecimalAttributeValue(attributeId, new DecimalValue(parsed));
        }

        throw new DomainException(
            $"Невозможно преобразовать значение типа {value.GetType().Name} в число. Ожидался decimal, int, long или string.",
            "AttributeValue.InvalidDecimalSource");
    }

    private static BoolAttributeValue CreateBool(int attributeId, object? value)
    {
        if (value is null)
            return new BoolAttributeValue(attributeId, null);

        if (value is bool b)
            return new BoolAttributeValue(attributeId, b);

        if (value is string s && bool.TryParse(s, out var parsedBool))
            return new BoolAttributeValue(attributeId, parsedBool);

        throw new DomainException("Некорректное булево значение", "AttributeValue.InvalidBool");
    }
}