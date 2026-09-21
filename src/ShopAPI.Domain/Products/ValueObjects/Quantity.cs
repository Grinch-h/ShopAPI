using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Products.ValueObjects;

public class Quantity : IntValueObject<Quantity>
{
    public Quantity(int value) : base(value) { }

    protected override DomainException? Validate(int value)
    {
        if (value < 0)
            return new DomainException("Количество товаров не может быть меньше нуля", "Quantity.Negative");

        return null;
    }
}