using MediatR;
using ShopAPI.Domain.Shared.Exceptions;
using ShopAPI.Domain.Interfaces.Repositories;

namespace ShopAPI.Application.Attributes.Queries.GetAttributeById;

public class GetAttributeByIdHandler
    : IRequestHandler<GetAttributeByIdQuery, AttributeDetailDto>
{
    private readonly ICategoryAttributeRepository _attributes;

    public GetAttributeByIdHandler(ICategoryAttributeRepository attributes)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
    }

    public async Task<AttributeDetailDto> Handle(
        GetAttributeByIdQuery request,
        CancellationToken ct)
    {
        var attribute = await _attributes.GetByIdAsync(request.AttributeId, ct)
            ?? throw new ScenarioException(
                $"Атрибут с id {request.AttributeId} не найден",
                "Attribute.NotFound");

        return new AttributeDetailDto(
            attribute.Id,
            attribute.Name.Value,
            attribute.ValueType.Value,
            attribute.Unit?.Value,
            attribute.IsActive);
    }
}