using MediatR;

namespace ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;

public record UpdateCategoryBasicInfoCommand(
    int CategoryId,
    string Name,
    string? ImageUrl,
    bool IsActive) : IRequest;