using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.CreateCategory;

public class CreateCategoryHandler
    : IRequestHandler<CreateCategoryCommand, int>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public CreateCategoryHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task<int> Handle(
        CreateCategoryCommand request,
        CancellationToken ct)
    {
        var category = await _uow.ExecuteInSerializableTransactionAsync(async innerCt =>
        {
            var created = await _service.CreateAsync(
                request.Name,
                request.ImageKey,
                request.IsActive,
                request.ParentCategoryId,
                request.AttributeIds ?? Array.Empty<int>(),
                innerCt);

            await _uow.SaveChangesAsync(innerCt);
            return created;
        }, ct);

        return category.Id;
    }
}