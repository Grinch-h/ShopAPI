using FluentValidation;

namespace ShopAPI.Application.Products.Commands.CreateProductCommand;

public class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    private static readonly string[] AllowedValueTypes = { "Text", "Decimal", "Bool" };

    public CreateProductValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Имя продукта не может быть пустым")
            .MaximumLength(45).WithMessage("Имя продукта не может превышать 45 символов");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");

        When(x => x.Price is not null, () =>
        {
            RuleFor(x => x.Price!.Value)
                .GreaterThan(0).WithMessage("Цена должна быть положительной");

            RuleFor(x => x.Price!.Currency)
                .NotEmpty().WithMessage("Валюта обязательна")
                .MaximumLength(3).WithMessage("Код валюты не может превышать 3 символа");
        });

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Количество не может быть отрицательным")
            .When(x => x.Quantity.HasValue);

        RuleFor(x => x.MainImageUrl)
            .MaximumLength(200).WithMessage("Ключ главного изображения не может превышать 200 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.MainImageUrl));

        RuleFor(x => x.AdditionalImageUrls)
            .Must(urls => urls is null || urls.Count <= 10)
            .WithMessage("Нельзя добавить больше 10 дополнительных изображений")
            .Must(urls => urls is null || urls.All(u => !string.IsNullOrWhiteSpace(u) && u.Length <= 200))
            .WithMessage("Каждый ключ изображения не может быть пустым или превышать 200 символов");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Описание не может превышать 2000 символов")
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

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