using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;

public class UpdateCategoryBasicInfoValidator
    : AbstractValidator<UpdateCategoryBasicInfoCommand>
{
    public UpdateCategoryBasicInfoValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя категории не может быть пустым")
            .MaximumLength(45).WithMessage("Имя категории не может превышать 45 символов");

        RuleFor(x => x.ImageUrl)
            .MaximumLength(200).WithMessage("Ключ изображения не может превышать 200 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageUrl));
    }
}