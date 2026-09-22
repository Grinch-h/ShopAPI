using MediatR;

namespace ShopAPI.Application.Categories.Queries.GetCategoryAttributeIds;

public record GetCategoryAttributeIdsQuery(int CategoryId)
    : IRequest<IReadOnlyList<CategoryTreeAttributeDto>>;