using FluentValidation;

namespace ShopAPI.Application.Attributes.Commands.DeleteCategoryAttribute;

public class DeleteCategoryAttributeValidator
    : AbstractValidator<DeleteCategoryAttributeCommand>
{
    public DeleteCategoryAttributeValidator()
    {
        RuleFor(x => x.AttributeId)
            .GreaterThan(0).WithMessage("AttributeId должен быть положительным");
    }
}