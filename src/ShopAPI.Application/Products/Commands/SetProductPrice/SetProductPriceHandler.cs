using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.SetProductPrice;

public class SetProductPriceHandler
    : IRequestHandler<SetProductPriceCommand>
{
    private readonly ProductDomainService _service;
    private readonly IUnitOfWork _uow;

    public SetProductPriceHandler(
        ProductDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        SetProductPriceCommand request,
        CancellationToken ct)
    {
        var price = request.Price is not null
            ? new Money(request.Price.Value, request.Price.Currency)
            : null;

        await _service.SetPriceAsync(request.ProductId, price, ct);
        await _uow.SaveChangesAsync(ct);
    }
}