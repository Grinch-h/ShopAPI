using FluentValidation;

namespace ShopAPI.Application.Products.Commands.SetProductMainImage;

public class SetProductMainImageValidator
    : AbstractValidator<SetProductMainImageCommand>
{
    public SetProductMainImageValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.ImageKey)
            .NotEmpty().WithMessage("Ключ изображения не может быть пустым")
            .MaximumLength(200).WithMessage("Ключ изображения не может превышать 200 символов")
            .When(x => x.ImageKey is not null);
    }
}