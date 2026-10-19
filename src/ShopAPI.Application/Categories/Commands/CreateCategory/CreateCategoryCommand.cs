using MediatR;

namespace ShopAPI.Application.Categories.Commands.CreateCategory;

public record CreateCategoryCommand(
    string Name,
    string? ImageKey,
    bool IsActive,
    int? ParentCategoryId,
    IReadOnlyList<int>? AttributeIds) : IRequest<int>;