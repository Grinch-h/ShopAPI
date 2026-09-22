using FluentValidation;

namespace ShopAPI.Application.Categories.Commands.DeleteCategory;

public class DeleteCategoryValidator
    : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryValidator()
    {
        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("CategoryId должен быть положительным");
    }
}