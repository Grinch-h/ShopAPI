using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Application.Products.Commands.SetProductMainImage;

public class SetProductMainImageHandler
    : IRequestHandler<SetProductMainImageCommand>
{
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public SetProductMainImageHandler(
        IProductRepository products,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        SetProductMainImageCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        if (request.ImageUrl is null)
            product.RemoveMainImage();
        else
            product.SetMainImage(new Image(request.ImageUrl));

        await _uow.SaveChangesAsync(ct);
    }
}