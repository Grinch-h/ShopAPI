using MediatR;

namespace ShopAPI.Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string? ImageUrl,
    bool IsActive,
    int? ParentCategoryId,
    IReadOnlyList<int>? AttributeIds) : IRequest<int>;