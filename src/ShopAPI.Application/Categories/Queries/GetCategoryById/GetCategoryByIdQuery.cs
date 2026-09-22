using MediatR;

namespace ShopAPI.Application.Categories.Queries.GetCategoryById;

public record GetCategoryByIdQuery(int CategoryId) : IRequest<CategoryDetailDto>;