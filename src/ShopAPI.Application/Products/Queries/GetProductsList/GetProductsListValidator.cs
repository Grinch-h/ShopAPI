using FluentValidation;

namespace ShopAPI.Application.Products.Queries.GetProductsList;

public class GetProductsListValidator
    : AbstractValidator<GetProductsListQuery>
{
    public GetProductsListValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным")
            .When(x => x.CategoryId.HasValue);

        RuleFor(x => x.Search)
            .MaximumLength(45).WithMessage("Поисковая строка не может превышать 45 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.Search));

        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page должен быть положительным");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize должен быть положительным")
            .LessThanOrEqualTo(100).WithMessage("PageSize не может превышать 100");
    }
}