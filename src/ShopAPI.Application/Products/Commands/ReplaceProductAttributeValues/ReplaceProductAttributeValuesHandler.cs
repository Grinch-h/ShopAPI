using MediatR;
using ShopAPI.Application.Products.Dtos;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.ReplaceProductAttributeValues;

public class ReplaceProductAttributeValuesHandler
    : IRequestHandler<ReplaceProductAttributeValuesCommand>
{
    private readonly ProductDomainService _service;
    private readonly IUnitOfWork _uow;

    public ReplaceProductAttributeValuesHandler(
        ProductDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        ReplaceProductAttributeValuesCommand request,
        CancellationToken ct)
    {
        var syncItems = request.AttributeValues.ToSyncItems();

        await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            await _service.ReplaceAttributeValuesAsync(request.ProductId, syncItems, innerCt);
            await _uow.SaveChangesAsync(innerCt);
        }, ct);
    }
}