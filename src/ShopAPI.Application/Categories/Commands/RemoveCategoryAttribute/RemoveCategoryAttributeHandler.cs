using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.RemoveCategoryAttribute;

public class RemoveCategoryAttributeHandler
    : IRequestHandler<RemoveCategoryAttributeCommand>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public RemoveCategoryAttributeHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        RemoveCategoryAttributeCommand request,
        CancellationToken ct)
    {
        await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            await _service.RemoveAttributeAsync(request.CategoryId, request.AttributeId, innerCt);
            await _uow.SaveChangesAsync(innerCt);
        }, ct);
    }
}