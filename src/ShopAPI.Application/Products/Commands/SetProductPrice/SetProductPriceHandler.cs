using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Services;
using ShopAPI.Domain.Shared.Exceptions;

namespace ShopAPI.Application.Products.Commands.SetProductPrice;

public class SetProductPriceHandler
    : IRequestHandler<SetProductPriceCommand>
{
    private readonly ProductDomainService _service;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _uow;

    public SetProductPriceHandler(
        ProductDomainService service,
        IProductRepository products,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _products = products ?? throw new ArgumentNullException(nameof(products));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        SetProductPriceCommand request,
        CancellationToken ct)
    {
        var product = await _products.GetByIdAsync(request.ProductId, ct)
            ?? throw new ScenarioException(
                $"Продукт с id {request.ProductId} не найден",
                "Product.NotFound");

        var price = request.Price is not null
            ? new Money(request.Price.Value, request.Price.Currency)
            : null;

        await _service.SetPriceAsync(request.ProductId, price, ct);

        _uow.SetOriginalRowVersion(product, request.RowVersion);
        await _uow.SaveChangesAsync(ct);
    }
}
