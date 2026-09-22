using FluentValidation;

namespace ShopAPI.Application.Attributes.Commands.ToggleCategoryAttribute;

public class ToggleCategoryAttributeValidator
    : AbstractValidator<ToggleCategoryAttributeCommand>
{
    public ToggleCategoryAttributeValidator()
    {
        RuleFor(x => x.AttributeId)
            .GreaterThan(0).WithMessage("AttributeId должен быть положительным");
    }
}