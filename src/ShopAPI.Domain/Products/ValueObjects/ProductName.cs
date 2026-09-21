using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Products.ValueObjects;

public class ProductName : StringValueObject<ProductName>
{
    public ProductName(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Имя товара не может быть пустым", "ProductName.Empty");

        if (value.Length > 45)
            return new DomainException("Имя товара не может превышать 45 символов", "ProductName.LengthOverflow");

        return null;
    }
}