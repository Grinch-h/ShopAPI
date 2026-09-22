using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Products.Commands.UpdateProductBasicInfo;

public class UpdateProductBasicInfoHandler
    : IRequestHandler<UpdateProductBasicInfoCommand>
{
    private readonly ProductDomainService _service;
    private readonly IUnitOfWork _uow;

    public UpdateProductBasicInfoHandler(
        ProductDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        UpdateProductBasicInfoCommand request,
        CancellationToken ct)
    {
        await _service.UpdateBasicInfoAsync(
            request.ProductId,
            request.Name,
            request.MainImageUrl,
            request.Description,
            request.IsActive,
            ct);

        await _uow.SaveChangesAsync(ct);
    }
}