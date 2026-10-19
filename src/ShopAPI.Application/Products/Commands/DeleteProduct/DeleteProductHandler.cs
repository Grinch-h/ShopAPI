using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.DeleteProduct;

public class DeleteProductHandler
    : IRequestHandler<DeleteProductCommand>
{
    private readonly IProductRepository _products;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public DeleteProductHandler(
        IProductRepository products,
        IImageStorage imageStorage,
        IUnitOfWork uow)
    {
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        DeleteProductCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        // Файлы удаляются до записи в БД — порядок из ТЗ (п. 2.2).
        if (product.MainImage is not null)
            await _imageStorage.DeleteAsync(product.MainImage.Value, ct);

        foreach (var image in product.AdditionalImages)
            await _imageStorage.DeleteAsync(image.Image.Value, ct);

        _products.Remove(product);
        await _uow.SaveChangesAsync(ct);
    }
}
