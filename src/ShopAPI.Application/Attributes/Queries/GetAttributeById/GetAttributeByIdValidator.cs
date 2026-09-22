using FluentValidation;

namespace ShopAPI.Application.Attributes.Queries.GetAttributeById;

public class GetAttributeByIdValidator
    : AbstractValidator<GetAttributeByIdQuery>
{
    public GetAttributeByIdValidator()
    {
        RuleFor(x => x.AttributeId)
            .GreaterThan(0).WithMessage("AttributeId должен быть положительным");
    }
}