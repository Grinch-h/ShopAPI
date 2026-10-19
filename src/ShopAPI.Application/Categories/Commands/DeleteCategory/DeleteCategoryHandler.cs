using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.DeleteCategory;

public class DeleteCategoryHandler
    : IRequestHandler<DeleteCategoryCommand>
{
    private readonly CategoryDomainService _service;
    private readonly ICategoryRepository _categories;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryHandler(
        CategoryDomainService service,
        ICategoryRepository categories,
        IImageStorage imageStorage,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _categories = categories ?? throw new ArgumentNullException(nameof(categories));
        _imageStorage = imageStorage ?? throw new ArgumentNullException(nameof(imageStorage));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        DeleteCategoryCommand request,
        CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(request.CategoryId, ct);
        var imageKey = category?.Image?.Value;

        await _service.DeleteAsync(request.CategoryId, ct);
        await _uow.SaveChangesAsync(ct);

        if (imageKey is not null)
            await _imageStorage.DeleteAsync(imageKey, ct);
    }
}
