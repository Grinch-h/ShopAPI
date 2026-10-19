using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;

public class UpdateProductBasicInfoHandler
    : IRequestHandler<UpdateProductBasicInfoCommand>
{
    private readonly ProductDomainService _service;
    private readonly IProductRepository _products;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public UpdateProductBasicInfoHandler(
        ProductDomainService service,
        IProductRepository products,
        IImageStorage imageStorage,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        UpdateProductBasicInfoCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct);
        var previousKey = product?.MainImage?.Value;

        await _service.UpdateBasicInfoAsync(
            request.ProductId,
            request.Name,
            request.MainImageKey,
            request.Description,
            request.IsActive,
            ct);

        if (product is not null)
            _uow.SetOriginalRowVersion(product, request.RowVersion);

        await _uow.SaveChangesAsync(ct);

        if (product is not null && previousKey is not null && previousKey != product.MainImage?.Value)
            await _imageStorage.DeleteAsync(previousKey, ct);
    }
}
