using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.SyncCategoryAttributes;

public class SyncCategoryAttributesValidator
    : AbstractValidator<SyncCategoryAttributesCommand>
{
    public SyncCategoryAttributesValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        RuleFor(x => x.AttributeIds)
            .NotNull().WithMessage("Список AttributeIds обязателен")
            .Must(ids => ids.All(id => id > 0))
            .WithMessage("Все AttributeId должны быть положительными")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Список AttributeId содержит дубликаты");
    }
}