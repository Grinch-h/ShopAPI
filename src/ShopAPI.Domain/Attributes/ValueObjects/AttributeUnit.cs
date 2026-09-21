using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Attributes.ValueObjects;

public class AttributeUnit : StringValueObject<AttributeUnit>
{
    public AttributeUnit(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Единицы измерения атрибута не могут быть пустыми", "AttributeUnit.Empty");

        if (value.Length > 25)
            return new DomainException("Название единиц измерения атрибута не может превышать 25 символов", "AttributeUnit.LengthOverflow");

        return null;
    }
}