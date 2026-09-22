using FluentValidation;

namespace ShopAPI.Application.Categories.Queries.GetCategoryById;

public class GetCategoryByIdValidator
    : AbstractValidator<GetCategoryByIdQuery>
{
    public GetCategoryByIdValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");
    }
}