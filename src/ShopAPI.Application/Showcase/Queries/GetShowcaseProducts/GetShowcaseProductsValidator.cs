using FluentValidation;

namespace ShopAPI.Application.Showcase.Queries.GetShowcaseProducts;

public class GetShowcaseProductsValidator : AbstractValidator<GetShowcaseProductsQuery>
{
    public GetShowcaseProductsValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page должен быть положительным");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize должен быть положительным")
            .LessThanOrEqualTo(100).WithMessage("PageSize не может превышать 100");
    }
}
