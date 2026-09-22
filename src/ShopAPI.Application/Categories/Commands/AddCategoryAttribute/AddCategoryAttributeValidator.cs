using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.AddCategoryAttribute;

public class AddCategoryAttributeValidator
    : AbstractValidator<AddCategoryAttributeCommand>
{
    public AddCategoryAttributeValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        RuleFor(x => x.AttributeId)
            .GreaterThan(0).WithMessage("AttributeId должен быть положительным");
    }
}