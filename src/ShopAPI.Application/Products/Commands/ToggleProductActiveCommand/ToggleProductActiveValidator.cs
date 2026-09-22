using FluentValidation;

namespace ShopAPI.Application.Products.Commands.ToggleProductActive;

public class ToggleProductActiveValidator
    : AbstractValidator<ToggleProductActiveCommand>
{
    public ToggleProductActiveValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");
    }
}