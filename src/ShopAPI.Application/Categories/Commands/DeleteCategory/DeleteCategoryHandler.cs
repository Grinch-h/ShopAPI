using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.DeleteCategory;

public class DeleteCategoryHandler
    : IRequestHandler<DeleteCategoryCommand>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken ct)
    {
        await _service.DeleteAsync(request.CategoryId, ct);
        await _uow.SaveChangesAsync(ct);
    }
}