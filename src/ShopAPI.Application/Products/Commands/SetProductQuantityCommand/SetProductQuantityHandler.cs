using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Products.ValueObjects;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.SetProductQuantity;

public class SetProductQuantityHandler
    : IRequestHandler<SetProductQuantityCommand>
{
    private readonly ProductDomainService _service;
    private readonly IUnitOfWork _uow;

    public SetProductQuantityHandler(
        ProductDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        SetProductQuantityCommand request,
        CancellationToken ct)
    {
        var quantity = request.Quantity.HasValue
            ? new Quantity(request.Quantity.Value)
            : null;

        await _service.SetQuantityAsync(request.ProductId, quantity, ct);
        await _uow.SaveChangesAsync(ct);
    }
}