using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Domain.Categories.ValueObjects;

public class CategoryName : StringValueObject<CategoryName>
{
    public CategoryName(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Имя категории не может быть пустым", "CategoryName.Empty");

        if (value.Length > 45)
            return new DomainException("Имя категории не может превышать 45 символов", "CategoryName.LengthOverflow");

        return null;
    }
}