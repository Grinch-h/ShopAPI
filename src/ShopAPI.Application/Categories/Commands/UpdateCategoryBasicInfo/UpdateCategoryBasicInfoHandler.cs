using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Categories.Commands.UpdateCategoryBasicInfo;

public class UpdateCategoryBasicInfoHandler
    : IRequestHandler<UpdateCategoryBasicInfoCommand>
{
    private readonly CategoryDomainService _service;
    private readonly ICategoryRepository _categories;
    private readonly IImageStorage _imageStorage;
    private readonly IUnitOfWork _uow;

    public UpdateCategoryBasicInfoHandler(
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
        UpdateCategoryBasicInfoCommand request,
        CancellationToken ct)
    {
        var category = await _categories.GetByIdAsync(request.CategoryId, ct);
        var previousKey = category?.Image?.Value;

        await _service.UpdateBasicInfoAsync(
            request.CategoryId,
            request.Name,
            request.ImageKey,
            request.IsActive,
            ct);

        if (category is not null)
            _uow.SetOriginalRowVersion(category, request.RowVersion);

        await _uow.SaveChangesAsync(ct);

        if (category is not null && previousKey is not null && previousKey != category.Image?.Value)
            await _imageStorage.DeleteAsync(previousKey, ct);
    }
}
