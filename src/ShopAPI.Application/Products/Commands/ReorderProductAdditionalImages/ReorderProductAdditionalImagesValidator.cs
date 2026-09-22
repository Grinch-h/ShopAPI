using FluentValidation;

namespace ShopAPI.Application.Products.Commands.ReorderProductAdditionalImages;

public class ReorderProductAdditionalImagesValidator
    : AbstractValidator<ReorderProductAdditionalImagesCommand>
{
    public ReorderProductAdditionalImagesValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("ProductId должен быть положительным");

        RuleFor(x => x.OrderedImageIds)
            .NotNull().WithMessage("Список OrderedImageIds обязателен")
            .Must(ids => ids.All(id => id > 0))
            .WithMessage("Все ImageId должны быть положительными")
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Список ImageId содержит дубликаты");
    }
}