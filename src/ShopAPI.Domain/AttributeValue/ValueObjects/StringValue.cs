using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.AttributeValue.ValueObjects;

public class StringValue : StringValueObject<StringValue>
{
    public StringValue(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Строковое значение не может быть пустым", "StringValue.Empty");

        if (value.Length > 50)
            return new DomainException("Строковое значение не может превышать 50 символов", "StringValue.TooLong");

        return null;
    }
}