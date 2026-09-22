using MediatR;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Interfaces.Repositories;

namespace ShopAPI.Application.Attributes.Commands.ToggleCategoryAttribute;

public class ToggleCategoryAttributeHandler
    : IRequestHandler<ToggleCategoryAttributeCommand>
{
    private readonly ICategoryAttributeRepository _attributes;
    private readonly IUnitOfWork _uow;

    public ToggleCategoryAttributeHandler(
        ICategoryAttributeRepository attributes,
        IUnitOfWork uow)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        ToggleCategoryAttributeCommand request,
        CancellationToken ct)
    {
        var attribute = await _attributes.GetByIdAsync(request.AttributeId, ct)
            ?? throw new ScenarioException(
                $"Атрибут с id {request.AttributeId} не найден",
                "Attribute.NotFound");

        attribute.Toggle();
        await _uow.SaveChangesAsync(ct);
    }
}