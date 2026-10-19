using MediatR;
using ShopAPI.Application.Abstractions;
using ShopAPI.Application.Attributes.Queries.GetAttributesList;
using ShopAPI.Domain.Interfaces.Repositories;

namespace ShopAPI.Application.Attributes.Queries.GetAllAttributes;

public class GetAllAttributesHandler
    : IRequestHandler<GetAllAttributesQuery, IReadOnlyList<AttributeListItemDto>>
{
    private readonly ICategoryAttributeRepository _attributes;

    public GetAllAttributesHandler(ICategoryAttributeRepository attributes)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
    }

    public async Task<IReadOnlyList<AttributeListItemDto>> Handle(
        GetAllAttributesQuery request,
        CancellationToken ct)
    {
        var attributes = await _attributes.GetAllAsync(ct);

        return attributes
            .Select(a => new AttributeListItemDto(
                a.Id,
                a.Name.Value,
                a.ValueType.Value,
                a.Unit?.Value,
                a.IsActive))
            .ToList();
    }
}
