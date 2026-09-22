using FluentValidation;

namespace ShopAPI.Application.Products.Commands.RemoveProductAdditionalImage;

public class RemoveProductAdditionalImageValidator
    : AbstractValidator<RemoveProductAdditionalImageCommand>
{
    public RemoveProductAdditionalImageValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.ImageId)
            .GreaterThan(0).WithMessage("ImageId должен быть положительным");
    }
}