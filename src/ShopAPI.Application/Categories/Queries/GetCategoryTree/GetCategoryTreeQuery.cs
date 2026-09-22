using MediatR;

namespace ShopAPI.Application.Categories.Queries.GetCategoryTree;

public record GetCategoryTreeQuery : IRequest<IReadOnlyList<CategoryTreeNodeDto>>;