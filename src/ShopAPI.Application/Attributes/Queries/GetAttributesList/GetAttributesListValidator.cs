using FluentValidation;

namespace ShopAPI.Application.Attributes.Queries.GetAttributesList;

public class GetAttributesListValidator
    : AbstractValidator<GetAttributesListQuery>
{
    public GetAttributesListValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page должен быть положительным");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("PageSize должен быть положительным")
            .LessThanOrEqualTo(100).WithMessage("PageSize не может превышать 100");
    }
}