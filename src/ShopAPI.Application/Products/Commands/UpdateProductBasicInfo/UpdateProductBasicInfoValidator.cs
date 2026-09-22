using FluentValidation;

namespace ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;

public class UpdateProductBasicInfoValidator
    : AbstractValidator<UpdateProductBasicInfoCommand>
{
    public UpdateProductBasicInfoValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя продукта не может быть пустым")
            .MaximumLength(45).WithMessage("Имя продукта не может превышать 45 символов");

        RuleFor(x => x.MainImageUrl)
            .MaximumLength(200).WithMessage("Ключ главного изображения не может превышать 200 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.MainImageUrl));

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Описание не может превышать 2000 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));
    }
}