using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.RemoveCategoryAttribute;

public class RemoveCategoryAttributeValidator
    : AbstractValidator<RemoveCategoryAttributeCommand>
{
    public RemoveCategoryAttributeValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        RuleFor(x => x.AttributeId)
            .GreaterThan(0).WithMessage("AttributeId должен быть положительным");
    }
}