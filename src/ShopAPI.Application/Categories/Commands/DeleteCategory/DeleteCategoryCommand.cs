using MediatR;

namespace ShopAPI.Application.Categories.Commands.DeleteCategory;

public record DeleteCategoryCommand(int CategoryId) : IRequest;