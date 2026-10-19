using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.CreateCategory;

public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя категории не может быть пустым")
            .MaximumLength(45).WithMessage("Имя категории не может превышать 45 символов");

        RuleFor(x => x.ImageKey)
            .MaximumLength(200).WithMessage("Ключ изображения не может превышать 200 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageKey));

        RuleFor(x => x.ParentCategoryId)
            .GreaterThan(0).WithMessage("ParentCategoryId должен быть положительным")
            .When(x => x.ParentCategoryId.HasValue);

        RuleFor(x => x.AttributeIds)
            .Must(ids => ids is null || ids.All(id => id > 0))
            .WithMessage("Все AttributeId должны быть положительными")
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("Список AttributeId содержит дубликаты");
    }
}