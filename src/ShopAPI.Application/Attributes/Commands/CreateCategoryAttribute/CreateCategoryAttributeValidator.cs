using FluentValidation;

namespace ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;

public class CreateCategoryAttributeValidator : AbstractValidator<CreateCategoryAttributeCommand>
{
    private static readonly string[] AllowedTypes = { "Text", "Decimal", "Bool" };

    public CreateCategoryAttributeValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя атрибута не может быть пустым")
            .MaximumLength(45).WithMessage("Имя атрибута не может превышать 45 символов");

        RuleFor(x => x.ValueTypeCode)
            .NotEmpty().WithMessage("Тип атрибута обязателен")
            .Must(t => AllowedTypes.Contains(t))
            .WithMessage("Тип атрибута должен быть одним из: Text, Decimal, Bool");

        RuleFor(x => x.Unit)
            .MaximumLength(25).WithMessage("Единица измерения не может превышать 25 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.Unit));

        RuleFor(x => x.Unit)
            .Must(u => string.IsNullOrWhiteSpace(u))
            .WithMessage("Единица измерения допустима только для атрибутов типа Decimal")
            .When(x => x.ValueTypeCode != "Decimal");
    }
}