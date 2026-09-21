using System.Collections.Immutable;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Attributes.ValueObjects;

public class AttributeValueType : StringValueObject<AttributeValueType>
{
    private static readonly ImmutableHashSet<string> AllowedCodes =
        ImmutableHashSet.Create("Text", "Decimal", "Bool");

    public static readonly AttributeValueType Text = new("Text");
    public static readonly AttributeValueType Decimal = new("Decimal");
    public static readonly AttributeValueType Bool = new("Bool");

    public AttributeValueType(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (!AllowedCodes.Contains(value))
            return new DomainException(
                $"Недопустимый тип атрибута: '{value}'. Ожидался один из: {string.Join(", ", AllowedCodes)}",
                "AttributeValueType.Invalid");

        return null;
    }
}