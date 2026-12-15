using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Shared.ValueObjects;

namespace ShopAPI.Application.Products.Commands.SetProductMainImage;

public class SetProductMainImageHandler
    : IRequestHandler<SetProductMainImageCommand>
{
    private readonly IProductRepository _products;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public SetProductMainImageHandler(
        IProductRepository products,
        IImageStorage imageStorage,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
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

        var previousKey = product.MainImage?.Value;

        if (request.ImageKey is null)
            product.RemoveMainImage();
        else
            product.SetMainImage(new Image(request.ImageKey));

        _uow.SetOriginalRowVersion(product, request.RowVersion);
        await _uow.SaveChangesAsync(ct);

        // Старый файл удаляем только после успешного сохранения (п. 1.6 ТЗ).
        if (previousKey is not null && previousKey != product.MainImage?.Value)
            await _imageStorage.DeleteAsync(previousKey, ct);
    }
}
