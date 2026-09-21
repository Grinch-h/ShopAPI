using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Domain.Shared.ValueObjects;

public class Image : StringValueObject<Image>
{
    public Image(string value) : base(value) { }

    protected override DomainException? Validate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return new DomainException("Ключ изображения не может быть пустым", "Image.EmptyKey");

        if (value.Contains(' '))
            return new DomainException("Ключ изображения не должен содержать пробелов", "Image.InvalidKey");

        var ext = Path.GetExtension(value)?.ToLowerInvariant();
        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png")
            return new DomainException("Поддерживаются только форматы JPG и PNG", "Image.UnsupportedFormat");

        return null;
    }
}