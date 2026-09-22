using FluentValidation;

namespace ShopAPI.Application.Products.Commands.SetProductPrice;

public class SetProductPriceValidator
    : AbstractValidator<SetProductPriceCommand>
{
    public SetProductPriceValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        When(x => x.Price is not null, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThan(0).WithMessage("Цена должна быть положительной");

            RuleFor(x => x.Price!.Currency)
                .NotEmpty().WithMessage("Валюта обязательна")
                .MaximumLength(3).WithMessage("Код валюты не может превышать 3 символа");
        });
    }
}