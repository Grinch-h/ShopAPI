using MediatR;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.ReplaceProductAttributeValues;

public class ReplaceProductAttributeValuesHandler
    : IRequestHandler<ReplaceProductAttributeValuesCommand>
{
    private readonly ProductDomainService _service;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public ReplaceProductAttributeValuesHandler(
        ProductDomainService service,
        IProductRepository products,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        ReplaceProductAttributeValuesCommand request,
        CancellationToken ct)
    {
        var syncItems = request.AttributeValues.ToSyncItems();

        await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            var product = await _products.GetByIdAsync(request.ProductId, innerCt)
                ?? throw new ScenarioException(
                    $"Продукт с id {request.ProductId} не найден",
                    "Product.NotFound");

            await _service.ReplaceAttributeValuesAsync(request.ProductId, syncItems, innerCt);

            _uow.SetOriginalRowVersion(product, request.RowVersion);
            await _uow.SaveChangesAsync(innerCt);
        }, ct);
    }
}
