using FluentValidation;

namespace ShopAPI.Application.Products.Commands.SetProductQuantity;

public class SetProductQuantityValidator
    : AbstractValidator<SetProductQuantityCommand>
{
    public SetProductQuantityValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Количество не может быть отрицательным")
            .When(x => x.Quantity.HasValue);
    }
}