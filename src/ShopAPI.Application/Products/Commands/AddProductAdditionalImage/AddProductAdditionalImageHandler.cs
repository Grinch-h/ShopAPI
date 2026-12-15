using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Application.Products.Commands.AddProductAdditionalImage;

public class AddProductAdditionalImageHandler
    : IRequestHandler<AddProductAdditionalImageCommand>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public AddProductAdditionalImageHandler(
        IProductRepository products,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        AddProductAdditionalImageCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        product.AddAdditionalImage(new Image(request.ImageKey));
        _uow.SetOriginalRowVersion(product, request.RowVersion);
        await _uow.SaveChangesAsync(ct);
    }
}