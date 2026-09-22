using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;

public class UpdateCategoryBasicInfoHandler
    : IRequestHandler<UpdateCategoryBasicInfoCommand>
{
    private readonly CategoryDomainService _service;
    private readonly IUnitOfWork _uow;

    public UpdateCategoryBasicInfoHandler(
        CategoryDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        UpdateCategoryBasicInfoCommand request,
        CancellationToken ct)
    {
        await _service.UpdateBasicInfoAsync(
            request.CategoryId,
            request.Name,
            request.ImageUrl,
            request.IsActive,
            ct);

        await _uow.SaveChangesAsync(ct);
    }
}