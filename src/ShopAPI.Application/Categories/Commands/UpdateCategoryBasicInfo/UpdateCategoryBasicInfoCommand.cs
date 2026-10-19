using MediatR;

namespace ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;

public record UpdateCategoryBasicInfoCommand(
    int CategoryId,
    string Name,
    string? ImageKey,
    bool IsActive,
    uint RowVersion) : IRequest;
