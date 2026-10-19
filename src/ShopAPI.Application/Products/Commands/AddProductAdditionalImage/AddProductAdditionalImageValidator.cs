using FluentValidation;

namespace ShopAPI.Application.Products.Commands.AddProductAdditionalImage;

public class AddProductAdditionalImageValidator
    : AbstractValidator<AddProductAdditionalImageCommand>
{
    public AddProductAdditionalImageValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.ImageKey)
            .NotEmpty().WithMessage("Ключ изображения обязателен")
            .MaximumLength(200).WithMessage("Ключ изображения не может превышать 200 символов");
    }
}