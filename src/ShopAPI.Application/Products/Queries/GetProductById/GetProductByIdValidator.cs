using FluentValidation;

namespace ShopAPI.Application.Products.Queries.GetProductById;

public class GetProductByIdValidator
    : AbstractValidator<GetProductByIdQuery>
{
    public GetProductByIdValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");
    }
}