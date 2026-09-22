using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Services;

namespace ShopAPI.Application.Attributes.Commands.CreateCategoryAttribute;

public class CreateCategoryAttributeHandler
    : IRequestHandler<CreateCategoryAttributeCommand, int>
{
    private readonly AttributeDomainService _service;
    private readonly IUnitOfWork _uow;

    public CreateCategoryAttributeHandler(
        AttributeDomainService service,
        IUnitOfWork uow)
    {
        _service = service ?? throw new ArgumentNullException(nameof(service));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task<int> Handle(
        CreateCategoryAttributeCommand request,
        CancellationToken ct)
    {
        var attribute = await _service.CreateAsync(
            request.Name,
            request.ValueTypeCode,
            request.Unit,
            ct);

        await _uow.SaveChangesAsync(ct);

        return attribute.Id;
    }
}