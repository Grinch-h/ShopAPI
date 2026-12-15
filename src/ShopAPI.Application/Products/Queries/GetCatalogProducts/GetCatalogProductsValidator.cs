using FluentValidation;

namespace ShopAPI.Application.Products.Queries.GetCatalogProducts;

public class GetCatalogProductsValidator : AbstractValidator<GetCatalogProductsQuery>
{
    public GetCatalogProductsValidator()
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
