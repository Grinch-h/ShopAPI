using FluentValidation;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProductById;

public class GetShowcaseProductByIdValidator : AbstractValidator<GetShowcaseProductByIdQuery>
{
    public GetShowcaseProductByIdValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");
    }
}
