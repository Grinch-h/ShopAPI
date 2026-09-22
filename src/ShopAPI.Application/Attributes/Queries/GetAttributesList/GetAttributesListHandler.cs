using MediatR;
using ShopAPI.Domain.Interfaces.Repositories;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Attributes.Queries.GetAttributesList;

public class GetAttributesListHandler
    : IRequestHandler<GetAttributesListQuery, PagedResult<AttributeListItemDto>>
{
    private readonly ICategoryAttributeRepository _attributes;

    public GetAttributesListHandler(ICategoryAttributeRepository attributes)
    {
        _attributes = attributes ?? throw new ArgumentNullException(nameof(attributes));
    }

    public async Task<PagedResult<AttributeListItemDto>> Handle(
        GetAttributesListQuery request,
        CancellationToken ct)
    {
        var paged = await _attributes.GetPagedAsync(
            request.Search,
            request.Page,
            request.PageSize,
            ct);

        var items = paged.Items
            .Select(a => new AttributeListItemDto(
                a.Id,
                a.Name.Value,
                a.ValueType.Value,
                a.Unit?.Value,
                a.IsActive))
            .ToList();

        return new PagedResult<AttributeListItemDto>(items, paged.TotalCount);
    }
}