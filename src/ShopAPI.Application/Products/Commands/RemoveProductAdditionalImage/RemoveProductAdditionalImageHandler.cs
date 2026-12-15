using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.RemoveProductAdditionalImage;

public class RemoveProductAdditionalImageHandler
    : IRequestHandler<RemoveProductAdditionalImageCommand>
{
    private readonly IProductRepository _products;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public RemoveProductAdditionalImageHandler(
        IProductRepository products,
        IImageStorage imageStorage,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        RemoveProductAdditionalImageCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        var image = product.AdditionalImages.FirstOrDefault(i => i.Id == request.ImageId)
            ?? throw new ScenarioException(
                $"Изображение с id {request.ImageId} не найдено",
                "Product.ImageNotFound");

        // Сначала сохраняем изменение и проверяем RowVersion, только потом удаляем файл:
        // при конфликте конкурентности картинка в БД остаётся на месте.
        var imageKey = image.Image.Value;

        product.RemoveAdditionalImage(request.ImageId);
        _uow.SetOriginalRowVersion(product, request.RowVersion);
        await _uow.SaveChangesAsync(ct);

        await _imageStorage.DeleteAsync(imageKey, ct);
    }
}
