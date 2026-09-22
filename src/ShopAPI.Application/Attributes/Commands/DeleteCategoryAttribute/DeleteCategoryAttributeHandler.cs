using MediatR;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Policies;

namespace ShopAPI.Application.Attributes.Commands.DeleteCategoryAttribute;

public class DeleteCategoryAttributeHandler
    : IRequestHandler<DeleteCategoryAttributeCommand>
{
    private readonly ICategoryAttributeRepository _attributes;
    private readonly AttributePolicy _attributePolicy;
    private readonly IUnitOfWork _uow;

    public DeleteCategoryAttributeHandler(
        ICategoryAttributeRepository attributes,
        AttributePolicy attributePolicy,
        IUnitOfWork uow)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
        _attributePolicy = attributePolicy ?? throw new ArgumentNullException(nameof(attributePolicy));
        _uow = uow ?? throw new ArgumentNullException(nameof(uow));
    }

    public async Task Handle(
        DeleteCategoryAttributeCommand request,
        CancellationToken ct)
    {
        var attribute = await _attributes.GetByIdAsync(request.AttributeId, ct)
            ?? throw new ScenarioException(
                $"Атрибут с id {request.AttributeId} не найден",
                "Attribute.NotFound");

        await _attributePolicy.EnsureNotUsedAsync(request.AttributeId, ct);

        _attributes.Remove(attribute);
        await _uow.SaveChangesAsync(ct);
    }
}