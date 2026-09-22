using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.AddCategoryAttribute;

public class AddCategoryAttributeHandler
    : IRequestHandler<AddCategoryAttributeCommand>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public AddCategoryAttributeHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        AddCategoryAttributeCommand request,
        CancellationToken ct)
    {
        await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            await _service.AddAttributeAsync(request.CategoryId, request.AttributeId, innerCt);
            await _uow.SaveChangesAsync(innerCt);
        }, ct);
    }
}