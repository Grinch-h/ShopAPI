using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.SyncCategoryAttributes;

public class SyncCategoryAttributesHandler
    : IRequestHandler<SyncCategoryAttributesCommand>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public SyncCategoryAttributesHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        SyncCategoryAttributesCommand request,
        CancellationToken ct)
    {
        await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            await _service.SyncAttributesAsync(request.CategoryId, request.AttributeIds, innerCt);
            await _uow.SaveChangesAsync(innerCt);
        }, ct);
    }
}