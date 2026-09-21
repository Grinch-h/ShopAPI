using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.AttributeValue.ValueObjects;

public class DecimalValue : DecimalValueObject<DecimalValue>
{
    public DecimalValue(decimal value) : base(value) { }

    protected override DomainException? Validate(decimal value)
    {
        return null;
    }
}