using FluentValidation;

namespace ShopAPI.Application.Categories.Queries.GetCategoryAttributeIds;

public class GetCategoryAttributeIdsValidator
    : AbstractValidator<GetCategoryAttributeIdsQuery>
{
    public GetCategoryAttributeIdsValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");
    }
}