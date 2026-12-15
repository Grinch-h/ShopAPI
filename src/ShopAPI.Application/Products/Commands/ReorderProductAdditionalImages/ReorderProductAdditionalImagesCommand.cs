using MediatR;

namespace ShopAPI.Application.Products.Commands.ReorderProductAdditionalImages;

public record ReorderProductAdditionalImagesCommand(
    int ProductId,
    IReadOnlyList<int> OrderedImageIds,
    uint RowVersion) : IRequest;