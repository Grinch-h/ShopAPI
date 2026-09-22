using FluentValidation;

namespace ShopAPI.Application.Products.Commands.ReplaceProductAttributeValues;

public class ReplaceProductAttributeValuesValidator
    : AbstractValidator<ReplaceProductAttributeValuesCommand>
{
    private static readonly string[] AllowedValueTypes = { "Text", "Decimal", "Bool" };

    public ReplaceProductAttributeValuesValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.AttributeValues)
            .NotNull().WithMessage("Список значений атрибутов обязателен");

        RuleForEach(x => x.AttributeValues)
            .ChildRules(av =>
            {
                av.RuleFor(a => a.AttributeId)
                    .GreaterThan(0).WithMessage("AttributeId должен быть положительным");

                av.RuleFor(a => a.ValueType)
                    .Must(t => AllowedValueTypes.Contains(t))
                    .WithMessage("ValueType должен быть одним из: Text, Decimal, Bool");

                av.RuleFor(a => a)
                    .Must(HaveConsistentValue)
                    .WithMessage("Значение должно соответствовать типу: Text→TextValue, Decimal→DecimalValue, Bool→BoolValue");
            });
    }

    private static bool HaveConsistentValue(Dtos.AttributeValueInputDto dto)
    {
        return dto.ValueType switch
        {
            "Text" => dto.DecimalValue is null && dto.BoolValue is null,
            "Decimal" => dto.TextValue is null && dto.BoolValue is null,
            "Bool" => dto.TextValue is null && dto.DecimalValue is null,
            _ => false
        };
    }
}