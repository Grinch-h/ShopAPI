using MediatR;

namespace ShopAPI.Application.Categories.Commands.SyncCategoryAttributes;

public record SyncCategoryAttributesCommand(
    int CategoryId,
    IReadOnlyList<int> AttributeIds) : IRequest;