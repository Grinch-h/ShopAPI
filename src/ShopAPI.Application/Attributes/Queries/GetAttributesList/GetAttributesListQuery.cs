using MediatR;
using ShopAPI.Domain.Shared;

namespace ShopAPI.Application.Attributes.Queries.GetAttributesList;

public record GetAttributesListQuery(
    string? Search,
    int Page,
    int PageSize) : IRequest<PagedResult<AttributeListItemDto>>;