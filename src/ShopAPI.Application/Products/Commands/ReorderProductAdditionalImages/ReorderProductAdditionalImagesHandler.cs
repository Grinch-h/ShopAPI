using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.ReorderProductAdditionalImages;

public class ReorderProductAdditionalImagesHandler
    : IRequestHandler<ReorderProductAdditionalImagesCommand>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ReorderProductAdditionalImagesHandler(
        IProductRepository products,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        ReorderProductAdditionalImagesCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        product.ReorderAdditionalImages(request.OrderedImageIds);
        _uow.SetOriginalRowVersion(product, request.RowVersion);
        await _uow.SaveChangesAsync(ct);
    }
}