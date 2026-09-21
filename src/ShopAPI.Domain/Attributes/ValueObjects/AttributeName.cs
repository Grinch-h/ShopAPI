using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Attributes.ValueObjects;

public class AttributeName : StringValueObject<AttributeName>
{
    public AttributeName(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Имя атрибута не может быть пустым", "AttributeName.Empty");

        if (value.Length > 45)
            return new DomainException("Имя атрибута не может превышать 45 символов", "AttributeName.LengthOverflow");

        return null;
    }
}