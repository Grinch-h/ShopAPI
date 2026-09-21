using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Products.ValueObjects;

public class ProductDescription : StringValueObject<ProductDescription>
{
    public ProductDescription(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Описание товара не может быть пустым", "ProductDescription.Empty");

        if (value.Length > 2000)
            return new DomainException("Описание товара не может превышать 2000 символов", "ProductDescription.TooLong");

        return null;
    }
}